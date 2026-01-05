using Projet_UAA6_Exam.BusinessExceptions;
using Projet_UAA6_Exam.Models;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;

namespace Projet_UAA6_Exam.Services
{


    public class CartService
    {
        List<CartItem> listeCart;

        // je déclare un constructeur par défault pour instancier ma liste
        public CartService()
        {

            listeCart = new List<CartItem>();
        }

        //je retourne ma liste pour le read only
        public IReadOnlyList<CartItem> Items
        {
            get { return listeCart; }
        }

        public void AddProduct(Product product, int quantity)
        {
            // j'évalue la quantité entrée en paramètre pour déclencher une exception si elle est inférieure ou égale à 0 car ça ne sert à rien d'additionner
            if (quantity <= 0)
                throw new ArgumentException();
            
            //un boolean pour savoir si le produit est existant dans la liste
            bool existe = false;

            //je parcours la liste avec une boucle  en comparant sur le produit s'il trouve alors existe = true et j'incrémente la quantité
            for(int i = 0; i < listeCart.Count && !existe ; i++)
            {
                
                if(listeCart[i].Product == product) { 
                    existe = true;
                    listeCart[i].Quantity+= quantity;}
            }

            // si non trouvé alors j'ajoute
            if(!existe)
                listeCart.Add(new CartItem { Product = product, Quantity = quantity });

        


        }


        public void RemoveProduct(Product product, int quantity)
        {
            var existe = listeCart.Find(e => e.Product == product);

            if( existe is null)
                throw new ProductNotFoundException();

            bool trouve = false;


            //je parcours la liste avec une boucle en comparant sur le produit s'il trouve alors existe = true 
            for (int i = 0; i < listeCart.Count && !trouve; i++)
            {
                if (listeCart[i].Product == product)
                {
                    trouve = true;
                    //si la quantité du produit de la liste est <=, alors je supprime le CartItem car pas la peine de garder un produit dont la quantité est 0 ou négative sinon je décremente tout simplement
                    if (listeCart[i].Quantity <= quantity)
                        listeCart.Remove(listeCart[i]);
                    else
                        listeCart[i].Quantity-= quantity;
                    

                }
            }

            // si n'existe pas alors déclenche une exception  
            /*if(!trouve)
                throw new ProductNotFoundException();*/

        }

        public double GetTotalPrice()
        {
            //si la liste est vide on return 0 ne sert à rien de continuer 
            if(listeCart.Count == 0)
            {
                return 0;
            }
           
            double totalPrice = 0;
            //On parcourt les éléments de la liste un à un pour calculer le prix total en incrémentant totalPrice par quantité du produit * son prix pour avoir la somme.
            foreach (CartItem item in listeCart)
            {
                totalPrice += (item.Quantity * item.Product.Price);
            }

            return totalPrice;
        }
    }
}
