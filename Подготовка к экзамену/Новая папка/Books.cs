using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Подготовка_к_экзамену.Новая_папка
{
    public class Books
    {
        public int ID {get; set;}

        public string Name {get; set;}

        public string Publisher {get; set;}

        public int YearPublished {get; set;}

        public int TotalCopies {get; set;}

        public bool DostypnoDlyaVudachi {get; set;}


        public int AuthorID {get; set;}

        [ForeignKey(nameof(AuthorID))]
        public Author? Author {get; set;}
    }
}
