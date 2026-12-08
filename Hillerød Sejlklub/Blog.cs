using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class Blog
    {
        public int BlogID { get; set; }
        public string Blognavn { get; set; }
        public string Content { get; set; }
        public string ImagePath { get; set; }

        //Kategori
        //H1
        //Metatekst
        //Metabeskrivelse - strutured data

        public Blog(string blognavn, string content, string imagePath)
        {
            Blognavn = blognavn;
            Content = content;
            ImagePath = imagePath;
        }


        public override string ToString()
        {
            return $"Blognavn: {Blognavn}\nContent: {Content}\nImagePath: {ImagePath}";
        }
    }




}
