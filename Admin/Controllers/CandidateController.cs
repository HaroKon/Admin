using Admin.Services;
using AspNetCore.Reporting.ReportExecutionService;
using AspNetCore.Reporting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model.Shared;

namespace Admin.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        CandidateServices _candidateServices;

        public CandidateController(CandidateServices candidateServices)
        {
            _candidateServices = candidateServices;

        }

        [HttpPost]
        public async Task<int> CandidateSave(Candidate c)
        {
            int ret = await _candidateServices.CandidateSave(c);
            return ret;
        }


        [HttpGet]
        public async Task<Candidate[]> CandidateList([FromQuery] string p)
        {
            var ret = await _candidateServices.Candidatelist(p);
            return ret.ToArray();
        }


        [HttpGet]
        public async Task<Candidate[]> Candidatelistvoting([FromQuery] string p)
        {
            var ret = await _candidateServices.Candidatelistvoting(p);
            return ret.ToArray();
        }

        [HttpGet]
        public async Task<Candidate[]> Candidatelistvotingselected([FromQuery] string p)
        {
            var ret = await _candidateServices.Candidatelistvotingselected(p);
            return ret.ToArray();
        }

        [HttpGet]
        public async Task<int> CandidateRemoveFromtheList([FromQuery] string voterid, string canid)
        {
            var ret = await _candidateServices.CandidateRemoveFromtheList(voterid, canid);
            return ret;
        }


        [HttpGet]
        public async Task<string> CandidatelistvotingselectedRerport([FromQuery] string p)
        {
            var ret = await _candidateServices.Candidatelistvotingselected(p);



            string mimtype = "";
            int extension = 1;
            byte[] file = null;

            try
            {
                var _reportPath = @"reports\SelectedCandidates.rdlc";

                LocalReport localReport = new LocalReport(_reportPath);

               // var data = await _istudents.StudentsPreReport(id);
                localReport.AddDataSource("DataSet1", ret);

                //var val = GenerateQRCodeString(data[0].rowID); ERROR!!

                var reportParams = new Dictionary<string, string>();
                reportParams.Add("CanList", "ss");

                if (reportParams != null && reportParams.Count > 0)
                {
                    List<ReportParameter> reportParameters = new List<ReportParameter>();
                    foreach (var record in reportParams)
                    {
                        reportParameters.Add(new ReportParameter());
                    }
                    // localReport.SetParameters(reportParameters);
                }


                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                var result = localReport.Execute(RenderType.Pdf, extension, parameters: reportParams);
                file = result.MainStream;



              
            }
            catch (Exception ex)
            {
               // return BadRequest(ex.Message);
            }
            return Convert.ToBase64String(file);
        }

     

    }
}
