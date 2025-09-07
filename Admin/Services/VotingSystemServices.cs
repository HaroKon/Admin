using Admin.Class;
using Model.Shared;
using MySql.Data.MySqlClient;
using System.Data;
using System.Reflection;

namespace Admin.Services
{
    public class VotingSystemServices
    {
        private readonly AppDb _constring;
        private MySqlParameter _param = new MySqlParameter();
        public string Returnparam;

        public VotingSystemServices(AppDb appDb)
        {
            _constring = appDb;
        }
        public async Task<List<Account>> accountlist()
        {

            List<Account> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_accountList", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Account
                        {
                            AccountID = Convert.ToInt32(rdr["AccountID"]),
                            Fullname = rdr["Fullname"].ToString(),
                            username = rdr["username"].ToString(),
                            pwd = rdr["pwd"].ToString(),
                            accountype = rdr["accountype"].ToString(),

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

        public async Task<List<Account>> UserLogin(string user, string pwd)
        {

            List<Account> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"SELECT * FROM `tbluseracc` where `username` = @user AND `pwd` = @pwd", con)
                    {

                        CommandType = CommandType.Text

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("@user", user);
                    com.Parameters.AddWithValue("@pwd", pwd);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Account
                        {
                            AccountID = Convert.ToInt32(rdr["AccountID"]),
                            Fullname = rdr["Fullname"].ToString(),
                            username = rdr["username"].ToString(),
                            pwd = rdr["pwd"].ToString(),
                            accountype = rdr["accountype"].ToString()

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


        public async Task<int> Votersave(Voter s)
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

                    com.Parameters.AddWithValue("pVoterID", s.VoterID);
                    com.Parameters.AddWithValue("PVoterCode", s.VoterCode);
                    com.Parameters.AddWithValue("pFirstName", s.FirstName);
                    com.Parameters.AddWithValue("pMiddleName", s.MiddleName);
                    com.Parameters.AddWithValue("pLastName", s.LastName);
                    com.Parameters.AddWithValue("pExt", s.Ext);
                    com.Parameters.AddWithValue("pAddress", s.Address);
                    com.Parameters.AddWithValue("pIsVoten", s.IsVote);

                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }

        public async Task<List<Voter>> Voterlist()
        {

            List<Voter> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_voterList", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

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
                            IsVote = (bool) rdr["IsVote"] //blob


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

        public async Task<int> Categorysave(Category s)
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

        public async Task<int> Candidatesave(Candidate s)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_candidateSave", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("pCandidateID", s.CandidateID);
                    com.Parameters.AddWithValue("pCandidateName", s.CandidateName);
                    com.Parameters.AddWithValue("pCategoryID", s.CategoryID);
                    com.Parameters.AddWithValue("pImage", s.Image);

                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }

        public async Task<List<Candidate>> Candidatelist()
        {

            List<Candidate> lst = new();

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

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);


                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Candidate
                        {
                            CandidateID = rdr["CandidateID"].ToString(),
                            CandidateName = rdr["CandidateName"].ToString(),
                            CategoryID = rdr["CategoryID"].ToString(),
                            Image = (byte[])rdr["Image"] 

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


        public async Task<string> VotingSave(Voting s)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_VoterPickSave", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    //PVoteID,PVoterID,PCategoryID,PCandidateID
                    com.Parameters.AddWithValue("PVoteID", s.VoteID);
                    com.Parameters.AddWithValue("PVoterID", s.VoterID);
                    com.Parameters.AddWithValue("PCategoryID", s.CategoryID);
                    com.Parameters.AddWithValue("PCandidateID", s.CandidateID);

                    _param.ParameterName = "P_OUT";
                    _param.Direction = ParameterDirection.Output;
                    _param.MySqlDbType = MySqlDbType.VarChar;

                    com.Parameters.Add(_param);

                    i = com.ExecuteNonQuery();
                    Returnparam = "";
                    Returnparam = com.Parameters["P_OUT"].Value.ToString();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return Returnparam;
            }
        }


        public async Task<List<CandidateResults>> VosteResults()
        {

            List<CandidateResults> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_get_results", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);


                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new CandidateResults
                        {
                           
                            CategoryName = rdr["CategoryName"].ToString(),
                            CandidateID = rdr["CandidateID"].ToString(),
                            CanNo = (int)rdr["CanNo"],
                            Name = rdr["Name"].ToString(),
                            Image = (byte[])rdr["Image"],
                            Total = rdr["Total"].ToString()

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

        public async Task<List<VoterTurn>> VoteTurns()
        {

            List<VoterTurn> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_get_turnout", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);


                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new VoterTurn
                        {

                            voters = rdr["voters"].ToString(),
                            turnout = rdr["turnout"].ToString()
                           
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


    }
}
