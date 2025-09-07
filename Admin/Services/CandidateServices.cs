using Admin.Class;
using Microsoft.AspNetCore.Mvc;
using Model.Shared;
using MySql.Data.MySqlClient;
using System.Data;

namespace Admin.Services
{
    public class CandidateServices
    {
        private readonly AppDb _constring;

        public CandidateServices(AppDb appDb)
        {
            _constring = appDb;
        }

        public async Task<int>CandidateSave(Candidate s)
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
                    com.Parameters.AddWithValue("pCanNo", s.CanNo);
                    com.Parameters.AddWithValue("pCategoryID", s.CategoryID);
                    com.Parameters.AddWithValue("PImage", s.Image);


                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {

                }
                finally { await con.CloseAsync().ConfigureAwait(false); }
                return i;
            }
        }

        public async Task<List<Candidate>> Candidatelist(string param)
        {
            param = (param == "none") ? "" : param;

            List<Candidate> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_candidateList", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("param", param);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Candidate
                        {
                            CandidateID = rdr["CandidateID"].ToString(),
                            CandidateName = rdr["CandidateName"].ToString(),
                            CanNo = (int)rdr["CanNo"],
                            CategoryID = rdr["CategoryID"].ToString(),//CategoryName
                            CategoryName = rdr["CategoryName"].ToString(),
                            Image = (byte[])rdr["Image"]  //blob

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

        public async Task<List<Candidate>> Candidatelistvoting(string p)
        {
        

            List<Candidate> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_get_candidate", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("pvoter", p);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Candidate
                        {
                            CandidateID = rdr["CandidateID"].ToString(),
                            CandidateName = rdr["CandidateName"].ToString(),
                            CanNo = (int)rdr["CanNo"],
                            CategoryID = rdr["CategoryID"].ToString(),//CategoryName
                            CategoryName = rdr["CategoryName"].ToString(),
                            Image = (byte[])rdr["Image"]  //blob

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

        public async Task<List<Candidate>> Candidatelistvotingselected(string p)
        {


            List<Candidate> lst = new();

            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand("sproc_get_selected_candidate", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();
                    com.Parameters.AddWithValue("pvoter", p);

                    var rdr = await com.ExecuteReaderAsync().ConfigureAwait(false);

                    while (await rdr.ReadAsync().ConfigureAwait(false))
                    {

                        lst.Add(new Candidate
                        {
                            CandidateID = rdr["CandidateID"].ToString(),
                            CandidateName = rdr["CandidateName"].ToString(),
                            CanNo = (int)rdr["CanNo"],
                            CategoryID = rdr["CategoryID"].ToString(),//CategoryName
                            CategoryName = rdr["CategoryName"].ToString(),
                            Image = (byte[])rdr["Image"]  //blob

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

        public async Task<int> CandidateRemoveFromtheList(string voterid, string canid)
        {
            int i = 0;


            using (var con = new MySqlConnection(_constring.GetConnnection()))
            {


                try
                {
                    await con.OpenAsync().ConfigureAwait(false);

                    var com = new MySqlCommand($"sproc_get_selected_candidate_delete", con)
                    {

                        CommandType = CommandType.StoredProcedure

                    };
                    com.Parameters.Clear();

                    com.Parameters.AddWithValue("pvoter", voterid);
                    com.Parameters.AddWithValue("pcanid", canid);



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
