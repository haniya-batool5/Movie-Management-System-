using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_in_c_.Movies
{
    internal class MovieService

    {
        private MovieRepository repo=new MovieRepository();
        private List<MovieModel> result = new List<MovieModel>();
       
        public List<MovieModel> ShowMoviesByGenre(string genre) {
            List<MovieModel> movie=repo.GetAll();
            List<MovieModel> result=new List<MovieModel>();
            for (int i = 0; i < movie.Count; i++)

            {
                if (movie[i].genre == genre)                     
                {
                    result.Add(movie[i]);
                }
            }
            return result;
        }
       
        public List<String> ShowGenreList()
        {
            List<MovieModel> movies=repo.GetAll();
            List<string> genrenames = new List<string>();
            for (int i = 0; i < movies.Count; i++) {
                bool alreadyAdded = false;

                for (int j = 0; j < genrenames.Count; j++)       
                {
                    if (genrenames[j] == movies[i].genre)
                    {
                        alreadyAdded = true;
                        break;
                    }
                }
                if (!alreadyAdded)
                {
                    genrenames.Add(movies[i].genre);
                }
            }
            return genrenames;
        }
        public int IndexOf(List<MovieModel> movies,string name,string genre)
        {
            for (int i = 0; i < movies.Count; i++)
            {
                int index = -1;
                if (movies[i].name.ToLower() == name.ToLower() && movies[i].genre.ToLower() == genre.ToLower()) 
                {
                    index= i;
                    return index;

                }
               
            }
            return -1;
        }
        public int IndexOf(List<MovieModel> movies, string name)
        {
            for (int i = 0; i < movies.Count; i++)
            {
                int index = -1;
                if (movies[i].name.ToLower() == name.ToLower()) 
                {
                    index = i;
                    return index;

                }

            }
            return -1;
        }
        public string AddMovie(MovieModel movie)
        {

            List<MovieModel> movies = repo.GetAll();
            if (IndexOf(movies, movie.name, movie.genre) != -1)                              
                return "This movie already exists in " + movie.genre;

      
            repo.Create(movie);
            return "";
        }
        public string FindGenre(string name)
        {
            List<MovieModel> movies = repo.GetAll();

            foreach (var movie in movies)
            {
                if (movie.name == name)
                {
                    return movie.genre;
                }
            }

            return "";
        }
        public bool UpdateMovie(string name,string newname,int newprice,string genre)
        {
            List<MovieModel> movies = repo.GetAll();
            
            int index=IndexOf(movies,name,genre);
            if(index != -1) {
                MovieModel updatedMovie = new MovieModel(newname, genre, newprice
       );
    
                return repo.Update(name,genre,updatedMovie);
            }
            else
            {
                return false;
            }
           
        }
        public bool DeleteMovie(string name,string genre) {
            return repo.Delete(name,genre);
        }
        public List<MovieModel> ViewAll()
        {
            return repo.GetAll();
        }
        public float FindPrice(string name, string genre) { 
          List<MovieModel> movies= repo.GetAll();
            int index = IndexOf(movies, name,genre);
            if(index!=-1)
            return movies[index].price;
            return -1;
        }
        public bool ApplyingDiscount(string moviename, string genre, int discount)
        {
           List<MovieModel> movies=repo.GetAll();
            int index = IndexOf(movies, moviename);
           
            if (index != -1)
            {
                float newprice = movies[index].price - (movies[index].price * discount / 100);
                MovieModel updatedmovie=new MovieModel(movies[index].name,
            movies[index].genre,
            newprice
        );

                return repo.Update(moviename, genre, updatedmovie);
         
            }
            return false;
        }
        public List<MovieModel> range(float start,float end)
        {
            List<MovieModel> movies= repo.GetAll();
            List<MovieModel> sel=new List<MovieModel>();
            if(movies.Count==0)
                return sel;
            for(int i=0;i<movies.Count;i++)
            {
                if(movies[i].price>=start && movies[i].price <= end)
                {
                    sel.Add(movies[i]);
                }
            }
            return sel;
        }
        public MovieModel ExactMatch(string word)
        {
            List<MovieModel> movies = repo.GetAll();
            MovieModel m=new MovieModel();
            for(int i=0; i<movies.Count;i++)
            {
                if (movies[i].name.Equals(word))
                {
                    m= movies[i];
                }
            }
            return m;
        }
        public List<MovieModel> ShowAllMovies()
        {
            return repo.GetAll();
        }
    }

}
