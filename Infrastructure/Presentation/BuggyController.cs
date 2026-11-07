using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuggyController :ControllerBase
    {


        [HttpGet("notfound")]
        public IActionResult GetNotFoundRequest()
        {

            //code

            return NotFound(); // 404 Not found
        
        
        }

        [HttpGet("servererror")]
        public IActionResult GetServerErrorRequest()
        {

            //code 

            throw new Exception();

            return Ok();
           
        
        
        }
        [HttpGet("badrequest")] //Client side error
        public IActionResult GetBadRequestError()
        {
            //Code
            return BadRequest();
        
        
        }
        [HttpGet("badrequest/{id}/{age}")] //Client side error
        public IActionResult GetBadRequestError(int id,int age) //Validation Error
        {


            //code
            return BadRequest();
        
        

        }


        [HttpGet("unauthorized")] 
        public IActionResult GetUnauthorizedRequest() //Validation Error
        {


            //code
            return Unauthorized(); //401
        
        
        }


    }
}
