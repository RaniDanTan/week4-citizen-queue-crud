using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CitizenQueue_Crud
{
    public sealed class QueueItem
    {
        public int QueueId { get; set; }
        public string CitizenName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public int PriorityLevel { get; set; }
    }

    public sealed class QueueRepository
    {
        private readonly string _connectionString;

        public QueueRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<QueueItem> GetAll()
        {
            const string sql = @"
                SELECT QueueId, CitizenName, ServiceType, PriorityLevel
                FROM dbo.QueueItems
                ORDER BY QueueId;";

            var list = new List<QueueItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new QueueItem
                {
                    QueueId = reader.GetInt32(0),
                    CitizenName = reader.GetString(1),
                    ServiceType = reader.GetString(2),
                    PriorityLevel = reader.GetInt32(3)
                });
            }

            return list;
        }

        public int Add(string citizenName, string serviceType, int priorityLevel)
        {
            const string sql = @"
                INSERT INTO dbo.QueueItems (CitizenName, ServiceType, PriorityLevel)
                VALUES (@CitizenName, @ServiceType, @PriorityLevel);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@CitizenName", SqlDbType.NVarChar, 100).Value = citizenName.Trim();
            cmd.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 50).Value = serviceType.Trim();
            cmd.Parameters.Add("@PriorityLevel", SqlDbType.Int).Value = priorityLevel;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public int Update(int queueId, string citizenName, string serviceType, int priorityLevel)
        {
            const string sql = @"
                UPDATE dbo.QueueItems
                SET CitizenName = @CitizenName,
                    ServiceType = @ServiceType,
                    PriorityLevel = @PriorityLevel
                WHERE QueueId = @QueueId;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@QueueId", SqlDbType.Int).Value = queueId;
            cmd.Parameters.Add("@CitizenName", SqlDbType.NVarChar, 100).Value = citizenName.Trim();
            cmd.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 50).Value = serviceType.Trim();
            cmd.Parameters.Add("@PriorityLevel", SqlDbType.Int).Value = priorityLevel;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public int Delete(int queueId)
        {
            const string sql = @"
                DELETE FROM dbo.QueueItems
                WHERE QueueId = @QueueId;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@QueueId", SqlDbType.Int).Value = queueId;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
