public class Cashier {

    int n;
    int discount;
    Dictionary<int, int> dict = new Dictionary<int, int>();
    int customer = 1;
    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        int m = products.Length;
        for(int i = 0; i < m; i++){
            dict[products[i]] = prices[i];
        }
    }
    
    public double GetBill(int[] product, int[] amount) {
        double price = 0.0;
        for(int i = 0; i < product.Length; i++){
            price += dict[product[i]] * amount[i];
        }
        if(customer == n) {
            price *= ((double)(100 - discount) / 100);
            customer = 1;
        }
        else customer++;
        Console.WriteLine(customer);
        return price;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */