// SKU = Stock Keeping Unit.
// SKU value format: <product #>-<2-letter color code>-<size code>
string sku = "01-MN-L";

string[] product = sku.Split('-');

string type = "";
string color = "";
string size = "";

switch (product[0])
{
    case "01":
    type = "Sweat Shirt";
    break;

    case "02":
    type = "T-Shirt";
    break;

    case "03":
    type = "Sweat pants";
    break;

    default:
    type = "Other";
    break;
}

switch (product[1])
{
    case "BL":
    color = "Black";
    break;

    case "MN":
    color = "Maroon";
    break;

    default:
    color = "White";
    break;
}

switch (product[2])
{
    case "S":
    size = "Small";
    break;

    case "M":
    size = "Medium";
    break;

    case "L":
    size = "Large";
    break;

    default:
    size = "One Size Fits All";
    break;
}

Console.WriteLine($"Product: {type} {color} {size}");



/*
int employeeLevel = 100;
string employeeName = "John Smith";

string title = "";

switch (employeeLevel)
{
    case 100:
    case 200:
    title = "Senior Associate";
    break;
    case 300:
    title = "Manager";
    break;
    case 400:  
    title = "Senior Manager";
    break;
    default:
    title = "Associate";
    break;
}

Console.WriteLine($"{employeeName}, {title}");


/*
string[] fraudulentntOrders = ["B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179"];


foreach (string order in fraudulentntOrders)
{
if (order.StartsWith("B"))
{
    Console.WriteLine($"Fraudulents: {order}");
}
}


int [] inventory = [ 200, 450, 700, 175, 250 ];
int sum = 0;
int bin = 0;

foreach (int items in inventory)
{
    sum += items;
    bin++;
    Console.WriteLine($"Bin {bin} : {items} items (Running total: {sum})");
}
 
 Console.WriteLine($"We have {sum} items in inventory.");
 */