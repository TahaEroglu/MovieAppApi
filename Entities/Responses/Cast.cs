using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entities.Responses
{
    public class Cast
    {
      
        public int Cast_Id { get; set; }

        
        public string Name { get; set; } = string.Empty;

 
        public string Character { get; set; } = string.Empty;

 
        public string? Profile_Path { get; set; }
    }

}
