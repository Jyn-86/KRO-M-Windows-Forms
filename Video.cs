using System;
using System.Collections.Generic;
using System.Text;

namespace Krom_Windows_Course_VRS
{
    public class Video
    {
        private string title, author, path, video_id = string.Empty;

        // Constructeur 
        public Video() 
        { 
            this.title = title;

            this.author = author;

            this.path = path;

            this.video_id = video_id;
        }

        // SET ; GET 
        public void set_title(string title) 
        { 
            this.title = title; 
        }

        public string get_title() 
        {  
            return this.title; 
        }
        public void set_author(string author) 
        { 
            this.author = author; 
        }

        public string get_author() 
        {  
            return this.author; 
        }
        public void set_path(string path) 
        { 
            this.path = path; 
        }

        public string get_path() 
        {  
            return this.path; 
        }
        public void set_video_id(string video_id) 
        { 
            this.video_id = video_id; 
        }

        public string get_video_id() 
        {  
            return this.video_id; 
        }


    }
}
