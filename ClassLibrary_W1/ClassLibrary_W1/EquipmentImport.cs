using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ReliabilitySystem.Models
{
    public class EquipmentImport
    {
        private readonly string ConnStr = System.Web.Configuration.WebConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public string company { get; set; }
        public string factory { get; set; }
        public string shop { get; set; }
        public string procc_area { get; set; }
        public string procc_line { get; set; }
        public int? enterprise_id { get; set; }
        public int? company_id { get; set; }
        public int? factory_id { get; set; }
        public int? shop_id { get; set; }
        public int? procc_area_id { get; set; }
        public int? procc_line_id { get; set; }

        public List<EquipmentImport> GetHierarchy_W(string company, string factory,
            string shop, string procc_area, string procc_line,
            int class_n=5)
        {
            List<EquipmentImport> hierarchies = new List<EquipmentImport>();
            int company_id = 0;
            try
            {
                SqlConnection conn;
                SqlCommand cmd;
                SqlDataReader reader;

                //compaany
                conn = new SqlConnection(ConnStr);
                string sqlStr = @"SELECT Top(1) id
	  ,company
  FROM company
  Where company = @company
";
                cmd = new SqlCommand(sqlStr);
                cmd.Parameters.Add(new SqlParameter("@company", company));
                cmd.Connection = conn;
                conn.Open();
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        EquipmentImport hierarchy = new EquipmentImport
                        {
                            company = reader.GetValue(reader.GetOrdinal("company")).ToString(),
                            factory = "",
                            shop = "",
                            procc_area = "",
                            procc_line = "",
                            company_id = reader.GetInt32(reader.GetOrdinal("id")),
                            factory_id = null,
                            shop_id = null,
                            procc_area_id = null,
                            procc_line_id = null,
                        };
                        hierarchies.Add(hierarchy);
                        company_id = reader.GetInt32(reader.GetOrdinal("id"));
                    }
                }
                else
                {
                    EquipmentImport hierarchy = new EquipmentImport
                    {
                        company_id = null,
                        factory_id = null,
                        shop_id = null,
                        procc_area_id = null,
                        procc_line_id = null,
                    };
                    hierarchies.Add(hierarchy);
                }
                reader.Close();
                cmd.ExecuteNonQuery();
                conn.Close();

                //factory
                conn = new SqlConnection(ConnStr);
                sqlStr = @"SELECT Top(1) id
	  ,factory
  FROM factory
  Where company_id = @company_id and factory = @factory
";
                cmd = new SqlCommand(sqlStr);
                cmd.Parameters.Add(new SqlParameter("@company_id", company_id));
                cmd.Parameters.Add(new SqlParameter("@factory", factory));
                cmd.Connection = conn;
                conn.Open();
                reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        hierarchies[0].factory = reader.GetValue(reader.GetOrdinal("factory")).ToString();
                        hierarchies[0].factory_id = reader.GetInt32(reader.GetOrdinal("id"));
                    }
                }
                reader.Close();
                cmd.ExecuteNonQuery();
                conn.Close();

                //shop
                if (class_n>=3)
                {
                    conn = new SqlConnection(ConnStr);
                    sqlStr = @"SELECT Top(1) shop.id
	  ,shop.shop
  FROM shop
  Where shop.factory_id = @factory_id and shop.shop = @shop
";
                    cmd = new SqlCommand(sqlStr);
                    cmd.Parameters.Add(new SqlParameter("@factory_id", hierarchies[0].factory_id));
                    cmd.Parameters.Add(new SqlParameter("@shop", shop));
                    cmd.Connection = conn;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            hierarchies[0].shop = reader.GetValue(reader.GetOrdinal("shop")).ToString();
                            hierarchies[0].shop_id = reader.GetInt32(reader.GetOrdinal("id"));
                        }
                    }
                    reader.Close();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
                else
                {
                    return hierarchies;
                }

                //procc_area
                if (class_n>=4)
                {
                    conn = new SqlConnection(ConnStr);
                    sqlStr = @"SELECT Top(1) id
	  ,procc_area
  FROM procc_area
  Where shop_id = @shop_id  and procc_area = @procc_area
";
                    cmd = new SqlCommand(sqlStr);
                    cmd.Parameters.Add(new SqlParameter("@shop_id ", hierarchies[0].shop_id));
                    cmd.Parameters.Add(new SqlParameter("@procc_area", procc_area));
                    cmd.Connection = conn;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            hierarchies[0].procc_area = reader.GetValue(reader.GetOrdinal("procc_area")).ToString();
                            hierarchies[0].procc_area_id = reader.GetInt32(reader.GetOrdinal("id"));
                        }
                    }
                    reader.Close();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                else
                {
                    return hierarchies;
                }

                //procc_line
                if (class_n>=5)
                {
                    conn = new SqlConnection(ConnStr);
                    sqlStr = @"SELECT Top(1) id
	  ,procc_line
  FROM procc_line
  Where procc_area_id  = @procc_area_id and procc_line = @procc_line
";
                    cmd = new SqlCommand(sqlStr);
                    cmd.Parameters.Add(new SqlParameter("@procc_area_id ", hierarchies[0].procc_area_id));
                    cmd.Parameters.Add(new SqlParameter("@procc_line", procc_line));
                    cmd.Connection = conn;
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            hierarchies[0].procc_line = reader.GetValue(reader.GetOrdinal("procc_line")).ToString();
                            hierarchies[0].procc_line_id = reader.GetInt32(reader.GetOrdinal("id"));
                        }
                    }
                    reader.Close();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
                else
                {
                    return hierarchies;
                }

            }
            catch
            {
                EquipmentImport hierarchy = new EquipmentImport
                {
                    procc_line_id = null
                };
                hierarchies.Add(hierarchy);
            }
            return hierarchies;
        }
    }
}