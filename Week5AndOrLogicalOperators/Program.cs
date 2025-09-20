//AND (&&) and OR (||) loical operators

// AND
// true && true => true
// 5>3  && 3<5  => true

// true && false => false
// 5>3  && 3>5   => false

// false && true => false
// 5<3   && 3<5  => false

// false && false => false
// 5<3   && 3>5   => False

string username, password; //username: admin //password: admin1234

Console.WriteLine("Enter username:");
username =  Console.ReadLine();

Console.WriteLine("Enter te password:");
password = Console.ReadLine();

//if (username == "admin" && password == "admin1234")
//{
//    Console.WriteLine("Welcome!");
//}
//else
//{
//    Console.WriteLine("Invalid Credentials!");
//}

//OR
//true || true  => true
//true || false => true
//false || true => true
//false || false => false

if (username != "admin" || password != "admin1234")
{
    Console.WriteLine("Invalid Credentials!");
}
else
{
    Console.WriteLine("Welcome!");
}
