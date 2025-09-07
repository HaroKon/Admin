using Admin.Class;
using Model.Shared;
using MySql.Data.MySqlClient;
using System.Data;

namespace Admin.Services
{
    public class VoterServices
    {
        private readonly AppDb _constring;
        private MySqlParameter _param = new MySqlParameter();

        public VoterServices(AppDb appDb)
        {
            _constring = appDb;
        }

        public async Task<int> VoterSave(Voter s)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_voterSave", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    //,,,,,,,

                    com.Parameters.AddWithValue("pVoterID", s.VoterID);
                    com.Parameters.AddWithValue("pVoterCode", s.VoterCode);
                    com.Parameters.AddWithValue("pFirstName", s.FirstName);
                    com.Parameters.AddWithValue("pMiddleName", s.MiddleName);
                    com.Parameters.AddWithValue("pLastName", s.LastName);
                    com.Parameters.AddWithValue("pExt", s.Ext);
                    com.Parameters.AddWithValue("pAddress", s.Address);
                    com.Parameters.AddWithValue("pIsVote", s.IsVote);


                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }

        public async Task<List<Voter>> Voterslist(string param)
        {
            param = (param == "none") ? "" : param;

            List<Voter> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_votersList", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("param", param);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Voter
                        {
                            VoterID = rdr["VoterID"].ToString(),
                            VoterCode = rdr["VoterCode"].ToString(),
                            FirstName = rdr["FirstName"].ToString(),
                            MiddleName = rdr["MiddleName"].ToString(),
                            LastName = rdr["LastName"].ToString(),
                            Ext = rdr["Ext"].ToString(),
                            Address = rdr["Address"].ToString(),
                            IsVote = (bool)rdr["IsVote"]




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

        public async Task<List<Voter>> VotersCode(string code)
        {
       
            List<Voter> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_voters_code", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("Pcode", code);


                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);



                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Voter
                        {
                            VoterID = rdr["VoterID"].ToString(),
                            VoterCode = rdr["VoterCode"].ToString(),
                            FirstName = rdr["FirstName"].ToString(),
                            MiddleName = rdr["MiddleName"].ToString(),
                            LastName = rdr["LastName"].ToString(),
                            Ext = rdr["Ext"].ToString(),
                            Address = rdr["Address"].ToString(),
                            IsVote = Convert.ToBoolean(rdr["IsVote"]),
                            Pout = rdr["Pout"].ToString(),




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


        public async Task<int> VoterRemover(string voterid)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_voters_delete", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("pvoter", voterid);
                    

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