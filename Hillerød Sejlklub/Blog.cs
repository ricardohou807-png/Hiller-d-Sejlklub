using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class Blog
    {
        public int BlogId { get; set; }
        public string BlogName { get; set; }
        public string Content { get; set; }
        

        //Kategori
        //H1
        //Metatekst
        //Metabeskrivelse

        public Blog(int id,string blognavn, string content)
        {
            BlogId = id;
            BlogName = blognavn;
            Content = content;
           
        }


        public override string ToString()
        {
            return $"BlogNr: {BlogId}\nBlognavn: {BlogName}\nContent: {Content}\n\n";
            
        }
    }




}
