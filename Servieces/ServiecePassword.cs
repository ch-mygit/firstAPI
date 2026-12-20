using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Models;
using Repositories;


namespace Services
{
    public class ServiecePassword : IServiecePassword
    {

        // POST api/<passwordsController>
        public int Post([FromBody] string value)
        {
            return Zxcvbn.Core.EvaluatePassword(value ?? "").Score;
        }

    }
}
