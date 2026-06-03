using MiPrimeraAPI.Data;
using MiPrimeraAPI.Models;
using System.Security.Cryptography.Xml;

namespace MiPrimeraAPI
{
    public class Seed
    {
        private readonly DataContext dataContext;
        public Seed(DataContext context) 
        {
            this.dataContext=context;
        }

        public void SeedDataContext()
        {
            if (!dataContext.AnimationStudios.Any()) 
            {
                var studios = new List<AnimationStudio>();
                var reviwer1 = new Reviewer() { FirstName = "Mark", LastName = "Smith" };
                var reviwere2 = new Reviewer() { FirstName = "Laura", LastName = "Sanchez" };

                AnimationStudio Pierrot = new AnimationStudio()
                {
                    Name= "Studio Pierrot",
                    FoundationDate= new DateTime(1979,1,1)

                };
                AnimationStudio Toei = new AnimationStudio()
                {
                    Name = "Toei Animation",
                    FoundationDate = new DateTime(1948, 1, 23)

                };

                Anime Naruto = new Anime()
                {
                    Name = "Naruto",
                    ReleaseDate = new DateTime(2002, 10, 3),
                    AnimationStudio = Pierrot,
                    Reviews = new List<Review>()
                    {
                        new Review()
                        {
                            Title="Naruto",Text="Naruto is the best of the Big three",StarRate=5.0f,
                            Reviewer= reviwer1
                        },
                        new Review()
                        {
                            Title="Naruto",Text="Naruto is the best protagonist",StarRate=5.0f,
                            Reviewer= reviwere2
                        }

                    }
                };

                Anime OnePiece = new Anime()
                {
                    Name = "One Piece",
                    ReleaseDate = new DateTime(1999, 10, 20),
                    AnimationStudio = Toei,
                    Reviews = new List<Review>()
                    {
                        new Review()
                        {
                            Title="One Piece",Text="Liffy is GOAT",StarRate=5.0f,
                            Reviewer= reviwer1
                        },
                        new Review()
                        {
                            Title="One Piece",Text="Luffy is the strongest protagonist",StarRate=5.0f,
                            Reviewer= reviwere2
                        }

                    }
                };


                Anime TokyoGhoul = new Anime()
                {
                    Name = "Tokyo Ghoul",
                    ReleaseDate = new DateTime(2014, 7, 4),
                    AnimationStudio = Pierrot,
                    Reviews = new List<Review>()
                    {
                        new Review()
                        {
                            Title="Tokyo Ghoul",Text="Kaneki is the best character",StarRate=5.0f,
                            Reviewer= reviwer1
                        },
                        new Review()
                        {
                            Title="Tokyo Ghoul",Text="Tokyo Ghoul is the best Anime",StarRate=5.0f,
                            Reviewer=reviwere2
                        }

                    }
                };

                Pierrot.Animes.Add(TokyoGhoul);
                Pierrot.Animes.Add(Naruto);
                Toei.Animes.Add(OnePiece);

                studios.Add(Toei);
                studios.Add(Pierrot);

                
                dataContext.AnimationStudios.AddRange(studios);
                dataContext.SaveChanges();

            }
        }

    }
}
