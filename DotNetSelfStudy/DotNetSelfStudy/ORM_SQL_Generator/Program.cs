
using System;
using System.Reflection;

namespace ORM_SQL_Generator
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute : Attribute
    {
        public string TableName;

        public TableAttribute(string name)
        {
            TableName = name;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnAttribute : Attribute
    {
        public string ColumnType;

        public ColumnAttribute(string type)
        {
            ColumnType = type;
        }
    }

    [Table("Employee")]
    public class Emp
    {
        [Column("int")]
        public int Id { get; set; }

        [Column("varchar(100)")]
        public string Name { get; set; }

        [Column("int")]
        public int Salary { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Type t = typeof(Emp);

            TableAttribute table =
                t.GetCustomAttribute<TableAttribute>();

            string query = "CREATE TABLE " +
                           table.TableName + " (";

            PropertyInfo[] properties = t.GetProperties();

            foreach (PropertyInfo p in properties)
            {
                ColumnAttribute col =
                    p.GetCustomAttribute<ColumnAttribute>();

                query += p.Name + " " +
                         col.ColumnType + ", ";
            }

            query = query.TrimEnd(',', ' ') + ")";

            Console.WriteLine(query);
        }
    }
}
