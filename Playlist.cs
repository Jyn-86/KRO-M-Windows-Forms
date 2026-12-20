using System;
using System.Collections.Generic;
using System.Text;

namespace Krom_Windows_Course_VRS
{
    public class Playlist
    {
        // Nom, Liste de Video 
        private string name, path; 
        // Créer une liste de type Video nommée TL_Video
        public List<Video> TL_Video;

        public void IniVar()
        {
            this.name = string.Empty; 
            this.path = string.Empty;
            // Instancier notre List Video
            this.TL_Video = new List<Video>();
        }

        public Playlist() 
        { 
            this.IniVar();
        }

        ~Playlist() 
        {
            // Vider la List 
            this.TL_Video.Clear();
            this.set_name(string.Empty);
            this.set_path(string.Empty);
            
        }

        // GET ; SET

        public void set_name(string name) 
        {
            if (name.Length > 0 && name != string.Empty)
            {
                this.name = name;
            }
            else throw new ArgumentNullException("Le nom de la playlist ne peut pas être vide");
        }
        public string get_name(string name) { return this.name; }
        public void set_path(string path) 
        {
            if (path.Length > 0 && path != string.Empty) {

                this.path = path;
            }
            else throw new ArgumentNullException("Le nom de la playlist ne peut pas être vide");
        }
        public string getPath() { return this.path; }
    }


}
