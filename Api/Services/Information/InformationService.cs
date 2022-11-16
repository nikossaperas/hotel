using Api.Interfaces;
using Framework.Models;
using System.Collections.Generic;
using System.Linq;

namespace Api.Services.Information
{
    public class InformationService : IInformationService
    {
        private IInMemoryCache<List<InformationItem>> InformationItemsCache { get; set; }

        public InformationService(IInMemoryCache<List<InformationItem>> informationItemsCache)
        {
            this.InformationItemsCache = informationItemsCache;
        }
        public void Start()
        {
            List<InformationItem> allInformationItems = GetAllInformationItems();
            this.InformationItemsCache.Set(allInformationItems);
        }

        private List<InformationItem> AllInformationItems
        {
            get
            {
                List<InformationItem> informationItems = this.InformationItemsCache.Get();
                if (informationItems == null || !informationItems.Any())
                    Start();

                return this.InformationItemsCache.Get();
            }
        }
        private List<InformationItem> GetAllInformationItems()
        {
            List<InformationItem> infoItems = new List<InformationItem>();

            infoItems.AddRange(GetRestaurants());
            infoItems.AddRange(GetMuseums());
            infoItems.AddRange(GetSouvenirs());
            infoItems.AddRange(GetTransportation());

            return infoItems;
        }

        public List<InformationItem> GetMuseumItems()
        {
            return AllInformationItems.Where(i => i.Type == "Museums").ToList();
        }

        public List<InformationItem> GetRestaurantItems()
        {
            return AllInformationItems.Where(i => i.Type == "Restaurants").ToList();
        }

        public List<InformationItem> GetSouvenirItems()
        {
            return AllInformationItems.Where(i => i.Type == "Souvenirs").ToList();
        }

        public List<InformationItem> GetTransportationItems()
        {
            return AllInformationItems.Where(i => i.Type == "Transportation").ToList();
        }

        private List<InformationItem> GetRestaurants()
        {
            List<InformationItem> informationItems = new List<InformationItem>();

            //1
            InformationItem georgiasGarden = new InformationItem
            {
                Id = 1,
                Title = "Georgia's Garden",
                Text = "In Mykonos' Chora. All day dar-restaurant.",
                MoreUrl = string.Empty,
                Type = "Restaurants",
                ImageName = "info_georgiasgarden"
            };
            informationItems.Add(georgiasGarden);

            //2
            InformationItem odosAraksame = new InformationItem
            {
                Id = 2,
                Title = "Odos Araksame",
                Text = "In Ano Mera square. Local kitchen.",
                MoreUrl = "https://www.facebook.com/people/odos-araksame/100070258205653/",
                Type = "Restaurants",
                ImageName = "info_odosaraksame"
            };
            informationItems.Add(odosAraksame);

            //3
            InformationItem tsaf = new InformationItem
            {
                Id = 3,
                Title = "Tsaf",
                Text = "In Ano Mera square. Fish restaurant.",
                MoreUrl = "https://www.facebook.com/Tsaf-Mykonos-957213430988781/",
                Type = "Restaurants",
                ImageName = "info_tsaf"
            };
            informationItems.Add(tsaf);

            //4
            InformationItem limnios = new InformationItem
            {
                Id = 4,
                Title = "Limnios",
                Text = "In Agios Stefanos. Local kitchen.",
                MoreUrl = "http://limniostavern.com/en/",
                Type = "Restaurants",
                ImageName = "info_limnios"
            };
            informationItems.Add(limnios);

            //5
            InformationItem baboulas = new InformationItem
            {
                Id = 5,
                Title = "Baboulas",
                Text = "In Mykonos' Chora. Gourmet Restaurant.",
                MoreUrl = "https://www.baboulasmykonos.gr/",
                Type = "Restaurants",
                ImageName = "info_baboulas"
            };
            informationItems.Add(baboulas);

            //6
            InformationItem obati = new InformationItem
            {
                Id = 6,
                Title = "Obati",
                Text = "Local and international kitchen. Interesting wine list. Glastros, Mykonos.",
                MoreUrl = "https://obati.gr/",
                Type = "Restaurants",
                ImageName = "info_obati"
            };
            informationItems.Add(obati);

            //7 
            InformationItem Dangelo = new InformationItem
            {
                Id = 7,
                Title = "Dangelo",
                Text = "In Windmills of Mykonos,Chora. Italian Restaurant.",
                MoreUrl = "https://dangelo.com.gr/",
                Type = "Restaurants",
                ImageName = "info_dangelo"
            };
            informationItems.Add(Dangelo);

            //8
            InformationItem maereio = new InformationItem
            {
                Id = 8,
                Title = "Casa Di Giorgio",
                Text = "In Mykonos' Chora. Italian Restaurant.",
                MoreUrl = "https://casadigiorgio-mykonos.gr/",
                Type = "Restaurants",
                ImageName = "info_casadigiorgio"
            };
            informationItems.Add(maereio);

            //9 
            InformationItem tokioJoe = new InformationItem
            {
                Id = 9,
                Title = "Tokyo Joe",
                Text = "In Ano Vrisi, My Mall. Sushi bar.",
                MoreUrl = "https://tokyojoe.gr/tokyo-joe-mykonos/",
                Type = "Restaurants",
                ImageName = "info_tokyojoe"
            };
            informationItems.Add(tokioJoe);

            return informationItems;
        }

        private List<InformationItem> GetMuseums()
        {
            List<InformationItem> informationItems = new List<InformationItem>();

            InformationItem tourliani = new InformationItem
            {
                Id = 1,
                Title = "Tourliani Monastery",
                Text = "Historic monastery dedicated to Virgin Mary. Wonderful architecture. Ano Mera sq.",
                MoreUrl = "https://mykonos.gr/en/ano-mera/",
                Type = "Museums",
                ImageName = "info_tourlianimonastery"
            };
            informationItems.Add(tourliani);

            InformationItem municipalGallery = new InformationItem
            {
                Id = 2,
                Title = "Municipal Gallery",
                Text = "Interesting exhibitions. Free of charge. Matogianni str.",
                MoreUrl = "https://www.facebook.com/kdeppam/?ref=br_rs",
                Type = "Museums",
                ImageName = "info_municipalgallery"
            };
            informationItems.Add(municipalGallery);

            InformationItem archeologicalMuseum = new InformationItem
            {
                Id = 3,
                Title = "Archeological Museum",
                Text = "Exhibition of life from pre-historic to late-Hellenistic Rhenia and Mykonos. Current Exhibition: “The Palace at 4 a.m.”: Modern artists are inspired by museum exhibits. Old Port, opposite to taxi station.",
                MoreUrl = "https://neon.org.gr/en/exhibition/the-palace-at-4-a-m-en/",
                Type = "Museums",
                ImageName = "info_archeologicaluseum"
            };
            informationItems.Add(archeologicalMuseum);

            InformationItem folkloreMuseum = new InformationItem
            {
                Id = 4,
                Title = "Folklore Museum",
                Text = "Shows the life of Mykonos’ inhabitants during the last four centuries. Interesting collections. Kastro, near Paraportiani church. Two annexes: “Lena’s House” (Matogianni str.) and “Boni’s Windmill” (Old Road to Ano Mera).",
                MoreUrl = "https://www.mykonosfolkloremuseum.gr",
                Type = "Museums",
                ImageName = "info_folkloremuseum"
            };
            informationItems.Add(folkloreMuseum);

            InformationItem milosBoni = new InformationItem
            {
                Id = 5,
                Title = "Milos Boni",
                Text = "An outdoor museum, built around Boni’s windmill built in the 16th century.",
                MoreUrl = "https://www.mykonosfolkloremuseum.gr",
                Type = "Museums",
                ImageName = "info_milosboni"
            };
            informationItems.Add(milosBoni);

            InformationItem maritimeMuseum = new InformationItem
            {
                Id = 6,
                Title = "Maritime Museum",
                Text = "Greek maritime history from ancient times to our days. Matogianni str.",
                MoreUrl = "http://aegean-maritime-museum.gr/en/aegean-maritime-museum-myconos",
                Type = "Museums",
                ImageName = "info_maritimemuseum"
            };
            informationItems.Add(maritimeMuseum);

            InformationItem lenasHouseMuseum = new InformationItem
            {
                Id = 7,
                Title = "'Lena’s House' Museum",
                Text = "Locally handmade jewelry and toys inspired by museum collections. Matogianni str.",
                MoreUrl = "https://www.facebook.com/Mykonos-Folklore-Museum-1470868149858200/?eid=ARAymQgdRtlMSi5H-OlaZ10I9rZ6KSu6mrtQOGzYPV4JA8on9JmOQGcvOAKVHGzpkbBl6Romb45ZIDVf",
                Type = "Museums",
                ImageName = "info_lenashousemuseum"
            };
            informationItems.Add(lenasHouseMuseum);

            return informationItems;
        }

        private List<InformationItem> GetSouvenirs()
        {
            List<InformationItem> informationItems = new List<InformationItem>();

            InformationItem tBar = new InformationItem
            {
                Id = 1,
                Title = "T-Bar",
                Text = "T-Shirts for everyone.",
                MoreUrl = "http://www.t-bar.gr/showroom",
                Type = "Souvenirs",
                ImageName = "info_tbar"
            };
            informationItems.Add(tBar);

            InformationItem mykonosFarmers = new InformationItem
            {
                Id = 2,
                Title = "Mykonos Farmers",
                Text = "Local cheesemaking combining traditional knowledge with modern techniques. Cooking classes. Agios Lazaros, Mykonos.",
                MoreUrl = "https://mykonosfarmers.com/el/",
                Type = "Souvenirs",
                ImageName = "info_mykonosfarmers"
            };
            informationItems.Add(mykonosFarmers);

            InformationItem kiposXidaki = new InformationItem
            {
                Id = 3,
                Title = "Kipos Xidaki",
                Text = "Local wines and spirits handmade in a small vineyard in Koutela.You can find them in Flora Market: 1)opposite to Mykonos aeroport, 2)Ano Mera center.",
                MoreUrl = "https://www.facebook.com/pg/gxydakis/about/?ref=page_internal",
                Type = "Souvenirs",
                ImageName = "info_kiposxidaki"
            };
            informationItems.Add(kiposXidaki);

            InformationItem beerMikonu = new InformationItem
            {
                Id = 4,
                Title = "Beer Mikonu",
                Text = "You can find the locally made beer in several bars, beach bars, taverns, supermarkets and restaurants. They also organize private tours and tasting.",
                MoreUrl = "http://www.mikonu.gr/",
                Type = "Souvenirs",
                ImageName = "info_beermikonu"
            };
            informationItems.Add(beerMikonu);

            InformationItem triciclo = new InformationItem
            {
                Id = 5,
                Title = "Triciclo Art Shop",
                Text = "Handmade souvenirs from Greek artists. Excellent quality. 3 Voinovits Ioanni str.",
                MoreUrl = "https://el-gr.facebook.com/pages/category/Art-Gallery/Triciclo-art-shop-Mykonos-1422591457989438/",
                Type = "Souvenirs",
                ImageName = "info_triciclo"
            };
            informationItems.Add(triciclo);

            return informationItems;
        }

        private List<InformationItem> GetTransportation()
        {
            List<InformationItem> informationItems = new List<InformationItem>();

            var bus = new InformationItem
            {
                Id = 1,
                Title = "Public Bus",
                Text = "",
                MoreUrl = "https://mykonosbus.com/bus-timetables/#1555957001095-b4b0a91c-695a",
                Type = "Transportation",
                ImageName = "info_bus"
            };
            informationItems.Add(bus);

            var firstvip = new InformationItem
            {
                Id = 2,
                Title = "First VIP",
                Text = "",
                MoreUrl = "+306977485013",
                Type = "Transportation",
                ImageName = "info_firstvip"
            };
            informationItems.Add(firstvip);

            var Aegean = new InformationItem
            {
                Id = 3,
                Title = "Kayak",
                Text = "",
                MoreUrl = "https://www.kayak.com/cars/",
                Type = "Transportation",
                ImageName = "info_kayak"
            };
            informationItems.Add(Aegean);

            return informationItems;
        }
    }
}
