/*
int arv1 = 100; // siis on arv 100
float arv2 = 25.5f;
int arv3 = 50;
int tulemus = arv1 + arv3; // siin on tehe
Console.WriteLine("Tulemus: " +tulemus); //kuvame tulemuse välja
Console.Writeline("https://meet.google.com/xjy-drff-qbf");
string tekst1 = "mingisugune tekst";
string tekst2 = "am thirst, give water"; // kasutajale esitatav tekst
Console.WriteLine(tekst1 + tekst2);
bool thisthing = false; //mingisugune olek
Console.WriteLine(thisthing);
string yourname = Console.ReadLine();
Console.WriteLine("Tere hommikust, õpilane: "+yourname);
*/
Console.WriteLine("Tere. Sisesta esimine liidetav arv");
int arv1 = int.Parse(Console.ReadLine());
Console.WriteLine("Tere. Sisesta esimine liidetav arv");
int arv2 = int.Parse(Console.ReadLine());
Console.WriteLine("Sisesta tehtemärk: / * + -");
string tehteyyp = Console.ReadLine();

int tulemus = 0;
if (tehteyyp == "+") 
{
    tulemus = arv1 + arv2;

}


Console.WriteLine(tulemus);

/* Kirjuta ka jagamis, korrutamis ning lahutusted */

// + liitmine
// / jagamine
// * korrutamine
// - lahutamine

Console.WriteLine("Tere. Sisesta esimine jagatav arv");
int jagatav1 = int.Parse(Console.ReadLine());
Console.WriteLine("Tere. Sisesta teine jagatav arv");
int jagatav2 = int.Parse(Console.ReadLine());
int jagamine = jagatav1 / jagatav2;
Console.WriteLine(jagamine);

Console.WriteLine("Tere. Sisesta esimine korrutav arv");
int korrutav1 = int.Parse(Console.ReadLine());
Console.WriteLine("Tere. Sisesta teine korrutav arv");
int korrutav2 = int.Parse(Console.ReadLine());
int korrutamine = korrutav1 * korrutav2;
Console.WriteLine(korrutamine);

Console.WriteLine("Tere. Sisesta esimine lahutav arv");
int lahutav1 = int.Parse(Console.ReadLine());
Console.WriteLine("Tere. Sisesta teine lahutav arv");
int lahutav2 = int.Parse(Console.ReadLine());
int lahutamine = lahutav1 - lahutav2;
Console.WriteLine(lahutamine);
