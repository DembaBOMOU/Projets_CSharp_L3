using System;
using System.Collections.Generic;
using System.Text;

namespace L3glMiniProjet.Data
{
    public class ListItem
    {
        public string Value {  get; set; }
        public string Text { get; set; }
    }
    public class LoadComBoBox
    {
        EcoleContext db = new EcoleContext();
        public List<ListItem> fillFiliere()
        {
            List<ListItem> laListe = new List<ListItem>();
            var liste = db.Filieres.ToList();

            laListe.Add(new ListItem
            {
                Value = null,
                Text = "Selectionner...."
            });

            foreach (var t in liste)
            {
                var item = new ListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Nom.ToString()
                };

                laListe.Add(item);
            }

            return laListe;
        }

    }
}
