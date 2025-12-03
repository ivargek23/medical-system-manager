using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public class MinioObjectResponse
    {
        public string ContentType { get; set; }
        public Stream Data { get; set; }
        public string Name { get; set; }
    }
}
