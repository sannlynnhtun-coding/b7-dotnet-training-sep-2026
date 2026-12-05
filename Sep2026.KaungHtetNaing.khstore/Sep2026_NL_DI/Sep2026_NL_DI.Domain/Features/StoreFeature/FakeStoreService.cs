using Sep2026_NL_DI.DataAccess.AppDbContextModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sep2026_NL_DI.Domain.Features.StoreFeature;

public class FakeStoreService : IStoreService
{
    public async Task<List<TbKhstore>> storeList()
    {
        List<TbKhstore> lst = new List<TbKhstore>();
        //TbKhstore store1 = new TbKhstore();
        //store1.StoreId = 1;
        //store1.StoreName = "Store 1";
        //store1.StoreAddress = "Address 1";
        //lst.Add(store1);
        //TbKhstore store2 = new TbKhstore();
        //store2.StoreId = 2;
        //store2.StoreName = "Store 2";
        //store2.StoreAddress = "Address 2";
        //lst.Add(store2);


lst.Add(new TbKhstore
        {
    Khstoreid = 1,
            Food = "Good Morning",
            Drink = "Cocacola",
            Price = 5000
        });

        lst.Add(new TbKhstore {
            Khstoreid = 2,
            Food = "Wan Wan",
            Drink = "Pepse",
            Price = 6000
        });

        return lst;
    }

}
