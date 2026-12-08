using System;
using System.IO;
using Dapper;
using Microsoft.Data.Sqlite;


namespace FYP_Project.Helpers
{
    public class DbHelper
    {
        private static string _connectionString;

        public static void Initialize(string connectionString, string contentRootPath, bool seedSampleData)
        {
            var builder = new SqliteConnectionStringBuilder(connectionString);
            if (builder.DataSource != ":memory:" && !Path.IsPathRooted(builder.DataSource))
            {
                builder.DataSource = Path.Combine(contentRootPath, builder.DataSource);
            }

            var databaseDirectory = Path.GetDirectoryName(builder.DataSource);
            if (!string.IsNullOrEmpty(databaseDirectory))
            {
                Directory.CreateDirectory(databaseDirectory);
            }

            _connectionString = builder.ToString();
            using (var db = GetConnection())
            {
                db.Open();
                db.Execute(@"
                    CREATE TABLE IF NOT EXISTS Colleges (
                        CollegeID INTEGER PRIMARY KEY,
                        CollegeName TEXT,
                        CollegeAbbv TEXT,
                        CollegeCounty TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Games (
                        GameID INTEGER PRIMARY KEY,
                        GameName TEXT,
                        GameDay TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Teams (
                        TeamID INTEGER PRIMARY KEY,
                        TeamName TEXT,
                        GameID INTEGER,
                        CollegeID INTEGER,
                        ImageURL TEXT
                    );
                    CREATE TABLE IF NOT EXISTS Players (
                        PlayerID INTEGER PRIMARY KEY,
                        GamerTag TEXT,
                        PlayerFirstName TEXT,
                        PlayerLastName TEXT,
                        PlayerAddress TEXT,
                        PlayerTelephone INTEGER,
                        TeamID INTEGER,
                        TwitchName TEXT,
                        emailAddress TEXT,
                        password TEXT,
                        UserType TEXT,
                        Captain INTEGER
                    );
                    CREATE TABLE IF NOT EXISTS Results (
                        ResultID INTEGER PRIMARY KEY,
                        Team1ID INTEGER,
                        Team2ID INTEGER,
                        Team1Score INTEGER,
                        Team2Score INTEGER,
                        WinningTeamID INTEGER,
                        LosingTeamID INTEGER,
                        MatchDate TEXT,
                        GameID INTEGER,
                        TwitchURL TEXT,
                        Verified INTEGER,
                        Completed INTEGER,
                        CompletedBy INTEGER,
                        Playoffs INTEGER,
                        ""Group"" INTEGER,
                        BallchasingLink TEXT
                    );
                    CREATE TABLE IF NOT EXISTS JoinRequests (
                        RequestID INTEGER PRIMARY KEY,
                        PlayerID INTEGER,
                        TeamID INTEGER,
                        Completed INTEGER
                    );
                    CREATE TABLE IF NOT EXISTS Challenges (
                        ChallengeID INTEGER PRIMARY KEY,
                        TeamID INTEGER,
                        ChallengerTeamID INTEGER,
                        ChallengeType TEXT,
                        ChallengeDate TEXT,
                        CompleteBy TEXT,
                        Accepted INTEGER
                    );
                    INSERT OR IGNORE INTO Games (GameID, GameName, GameDay)
                    VALUES
                        (0, 'Rocket League', 'TBD'),
                        (1, 'Valorant', 'TBD'),
                        (2, 'League of Legends', 'TBD'),
                        (3, 'CS:GO', 'TBD');");

                if (seedSampleData)
                {
                    SeedSampleData(db);
                }
            }
        }

        private static void SeedSampleData(SqliteConnection db)
        {
            var existingData = db.QuerySingle<int>(@"
                SELECT
                    (SELECT COUNT(*) FROM Colleges) +
                    (SELECT COUNT(*) FROM Teams) +
                    (SELECT COUNT(*) FROM Players) +
                    (SELECT COUNT(*) FROM Results) +
                    (SELECT COUNT(*) FROM JoinRequests) +
                    (SELECT COUNT(*) FROM Challenges);");
            if (existingData > 0)
            {
                return;
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Demo123!");
            var now = DateTime.Now;

            using (var transaction = db.BeginTransaction())
            {
                db.Execute(@"
                    INSERT INTO Colleges (CollegeID, CollegeName, CollegeAbbv, CollegeCounty)
                    VALUES (@CollegeID, @CollegeName, @CollegeAbbv, @CollegeCounty);",
                    new[]
                    {
                        new { CollegeID = 1, CollegeName = "West Coast College", CollegeAbbv = "WCC", CollegeCounty = "Galway" },
                        new { CollegeID = 2, CollegeName = "Northshore University", CollegeAbbv = "NSU", CollegeCounty = "Dublin" },
                        new { CollegeID = 3, CollegeName = "Riverbend Institute", CollegeAbbv = "RBI", CollegeCounty = "Cork" },
                        new { CollegeID = 4, CollegeName = "Lakeside University", CollegeAbbv = "LSU", CollegeCounty = "Limerick" }
                    },
                    transaction);

                var teamNames = new[]
                {
                    "West Coast Falcons", "Northshore Titans",
                    "West Coast Vipers", "Riverbend Comets",
                    "Northshore Scholars", "Lakeside Legends",
                    "Riverbend Counterforce", "West Coast Aces"
                };
                var teamImages = new[]
                {
                    "Rocket-League-Emblem.png", "Rocket-League-Emblem.png",
                    "Val-Logo.png", "Val-Logo.png",
                    "League-of-Legends-Logo.png", "League-of-Legends-Logo.png",
                    "csgo_logo.png", "csgo_logo.png"
                };
                var collegeIds = new[] { 1, 2, 1, 3, 2, 4, 3, 1 };

                for (var index = 0; index < teamNames.Length; index++)
                {
                    var teamId = index + 1;
                    var gameId = index / 2;
                    db.Execute(@"
                        INSERT INTO Teams (TeamID, TeamName, GameID, CollegeID, ImageURL)
                        VALUES (@TeamID, @TeamName, @GameID, @CollegeID, @ImageURL);",
                        new
                        {
                            TeamID = teamId,
                            TeamName = teamNames[index],
                            GameID = gameId,
                            CollegeID = collegeIds[index],
                            ImageURL = teamImages[index]
                        },
                        transaction);
                }

                const string insertPlayer = @"
                    INSERT INTO Players
                        (PlayerID, GamerTag, PlayerFirstName, PlayerLastName, PlayerAddress,
                         PlayerTelephone, TeamID, TwitchName, emailAddress, password, UserType, Captain)
                    VALUES
                        (@PlayerID, @GamerTag, @PlayerFirstName, @PlayerLastName, @PlayerAddress,
                         @PlayerTelephone, @TeamID, @TwitchName, @emailAddress, @password, @UserType, @Captain);";

                db.Execute(insertPlayer, new
                {
                    PlayerID = 1,
                    GamerTag = "DemoAdmin",
                    PlayerFirstName = "Demo",
                    PlayerLastName = "Admin",
                    PlayerAddress = "Sample account",
                    PlayerTelephone = 0,
                    TeamID = (int?)null,
                    TwitchName = (string)null,
                    emailAddress = "admin@demo.test",
                    password = passwordHash,
                    UserType = "Admin",
                    Captain = 0
                }, transaction);

                for (var index = 0; index < teamNames.Length; index++)
                {
                    var teamId = index + 1;
                    var teamCode = (index / 2) switch
                    {
                        0 => "rl",
                        1 => "valorant",
                        2 => "lol",
                        _ => "csgo"
                    };
                    var teamNumber = index % 2 + 1;

                    db.Execute(insertPlayer, new
                    {
                        PlayerID = teamId + 1,
                        GamerTag = "Captain" + teamId,
                        PlayerFirstName = "Captain",
                        PlayerLastName = "Sample" + teamId,
                        PlayerAddress = "Sample account",
                        PlayerTelephone = 0,
                        TeamID = (int?)teamId,
                        TwitchName = (string)null,
                        emailAddress = $"captain.{teamCode}{teamNumber}@demo.test",
                        password = passwordHash,
                        UserType = "Player",
                        Captain = 1
                    }, transaction);

                    db.Execute(insertPlayer, new
                    {
                        PlayerID = teamId + 9,
                        GamerTag = "Player" + teamId,
                        PlayerFirstName = "Player",
                        PlayerLastName = "Sample" + teamId,
                        PlayerAddress = "Sample account",
                        PlayerTelephone = 0,
                        TeamID = (int?)teamId,
                        TwitchName = (string)null,
                        emailAddress = $"player.{teamCode}{teamNumber}@demo.test",
                        password = passwordHash,
                        UserType = "Player",
                        Captain = 0
                    }, transaction);
                }

                db.Execute(@"
                    INSERT INTO Players
                        (PlayerID, GamerTag, PlayerFirstName, PlayerLastName, PlayerAddress,
                         PlayerTelephone, TeamID, TwitchName, emailAddress, password, UserType, Captain)
                    VALUES
                        (18, 'FreeAgent', 'Free', 'Agent', 'Sample account',
                         0, NULL, NULL, 'free.agent@demo.test', @Password, 'Player', 0);",
                    new { Password = passwordHash },
                    transaction);

                db.Execute(@"
                    INSERT INTO JoinRequests (RequestID, PlayerID, TeamID, Completed)
                    VALUES (1, 18, 1, 0);",
                    transaction: transaction);

                db.Execute(@"
                    INSERT INTO Challenges
                        (ChallengeID, TeamID, ChallengerTeamID, ChallengeType, ChallengeDate, CompleteBy, Accepted)
                    VALUES
                        (1, 2, 1, 'Score 3 Goals', @ChallengeDate, @CompleteBy, 0),
                        (2, 4, 3, 'Win 2 Matches', @ChallengeDate, @CompleteBy, 1),
                        (3, 6, 5, 'Kill 5 Players', @ChallengeDate, @CompleteBy, 2);",
                    new
                    {
                        ChallengeDate = now.AddDays(-1),
                        CompleteBy = now.AddDays(7)
                    },
                    transaction);

                const string insertResult = @"
                    INSERT INTO Results
                        (ResultID, Team1ID, Team2ID, Team1Score, Team2Score, WinningTeamID, LosingTeamID,
                         MatchDate, GameID, TwitchURL, Verified, Completed, CompletedBy, Playoffs, ""Group"", BallchasingLink)
                    VALUES
                        (@ResultID, @Team1ID, @Team2ID, @Team1Score, @Team2Score, @WinningTeamID, @LosingTeamID,
                         @MatchDate, @GameID, @TwitchURL, @Verified, @Completed, @CompletedBy, @Playoffs, @Group, @BallchasingLink);";

                for (var gameId = 0; gameId < 4; gameId++)
                {
                    var team1Id = gameId * 2 + 1;
                    var team2Id = team1Id + 1;

                    db.Execute(insertResult, new
                    {
                        ResultID = gameId + 1,
                        Team1ID = (int?)team1Id,
                        Team2ID = (int?)team2Id,
                        Team1Score = 4,
                        Team2Score = 2,
                        WinningTeamID = (int?)team1Id,
                        LosingTeamID = (int?)team2Id,
                        MatchDate = now.AddDays(-14),
                        GameID = gameId,
                        TwitchURL = (string)null,
                        Verified = 1,
                        Completed = 1,
                        CompletedBy = (int?)team1Id,
                        Playoffs = 0,
                        Group = 1,
                        BallchasingLink = (string)null
                    }, transaction);

                    db.Execute(insertResult, new
                    {
                        ResultID = gameId + 5,
                        Team1ID = (int?)team1Id,
                        Team2ID = (int?)team2Id,
                        Team1Score = 2,
                        Team2Score = 3,
                        WinningTeamID = (int?)team2Id,
                        LosingTeamID = (int?)team1Id,
                        MatchDate = now.AddDays(-2),
                        GameID = gameId,
                        TwitchURL = (string)null,
                        Verified = 0,
                        Completed = 1,
                        CompletedBy = (int?)team1Id,
                        Playoffs = 0,
                        Group = 1,
                        BallchasingLink = (string)null
                    }, transaction);

                    db.Execute(insertResult, new
                    {
                        ResultID = gameId + 9,
                        Team1ID = (int?)team1Id,
                        Team2ID = (int?)team2Id,
                        Team1Score = 0,
                        Team2Score = 0,
                        WinningTeamID = (int?)null,
                        LosingTeamID = (int?)null,
                        MatchDate = now.AddDays(3 + gameId),
                        GameID = gameId,
                        TwitchURL = (string)null,
                        Verified = 0,
                        Completed = 0,
                        CompletedBy = (int?)null,
                        Playoffs = 0,
                        Group = 1,
                        BallchasingLink = (string)null
                    }, transaction);
                }

                transaction.Commit();
            }
        }

        public static SqliteConnection GetConnection()
        {
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("The database has not been initialized.");
            }

            return new SqliteConnection(_connectionString);
        }
    }
}
