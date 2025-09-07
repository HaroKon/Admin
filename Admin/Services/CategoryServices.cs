using Admin.Class;
using Model.Shared;
using MySql.Data.MySqlClient;
using System.Data;

namespace Admin.Services
{
    public class CategoryServices
    {
        private readonly AppDb _constring;

        public CategoryServices(AppDb appDb)
        {
            _constring = appDb;
        }

        public async Task<int> CategorySave(Category s)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_categorySave", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("pCategoryID", s.CategoryID);
                    com.Parameters.AddWithValue("pCategoryName", s.CategoryName);
                    com.Parameters.AddWithValue("pNumOfOfficerToBeVoted", s.NumOfOfficerToBeVoted);


                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }

        public async Task<List<Category>> Categorylist(string param)
        {
            param = (param == "none") ? "" : param;

            List<Category> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_categoryList", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("param", param);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Category
                        {
                            CategoryID = rdr["CategoryID"].ToString(),
                            CategoryName = rdr["CategoryName"].ToString(),
                            NumOfOfficerToBeVoted = Convert.ToInt32(rdr["NumOfOfficerToBeVoted"]) //blob

                        });
                    }
                    await rdr.CloseAsync().ConfigureAwait(false);
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return lst;
            }
        }



        public async Task<int> CatRemover(string catid)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_cat_delete", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("pcatid", catid);


                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }
    }
}
