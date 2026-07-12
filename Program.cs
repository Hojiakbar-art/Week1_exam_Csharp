// Task 1
/* int a=Convert.ToInt32(Console.ReadLine());
int[] nums = new int[a];
for (int i = 0; i < a; i++)
{
    nums[i]=Convert.ToInt32(Console.ReadLine());
}
int b=Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < a; i++)
{
    if(i==b)
    {
        continue;
    }
    System.Console.Write(nums[i]+" ");
} */

// Task 2
/* int Evencount(int a)
{
    int even=0;
    for(int j=a; j>0; j /= 10)
    {
        int i=j%10;
        if(i%2==0)even++;
    }
    return even;
}
int Oddcount(int a)
{
    int odd=0;
    for(int j=a; j>0; j /= 10)
    {
        int i=j%10;
        if(i%2!=0)odd++;
    }
    return odd;
}
int Digitcount(int a)
{
    int digit=0;
    for(int j=a; j>0; j /= 10)
    {
        int i=j%10;
        if(i>0 || i<0)digit++;
    }
    return digit;
}
int SumDigit(int a)
{
    int sum=0;
    for(int j=a; j>0; j /= 10)
    {
        int i=j%10;
        sum+=i;
    }
    return sum;
}
int a=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Even: "+Evencount(a));
System.Console.WriteLine("Odd: "+Oddcount(a));
System.Console.WriteLine("Digits: "+Digitcount(a));
System.Console.WriteLine("Sum: "+SumDigit(a)); */


// Task 3
/* string IsPalindrome(int a)
{
    int a1=a/1000;
    int a2=a/100%10;
    int a3=a/10%10;
    int a4=a%10;
    if (a4==a1 && a3==a2)
    {
        return "Yes";
    }
    else
    {
        return "No";
    }
}
int a=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine(IsPalindrome(a)); */

// Task 4
/* int SumofDigits(int a)
{
    int sum=0;
    for(int i=a; i>0; i /= 10)
    {
        int j=i%10;
        sum+=j;
    }
    return sum;
}
int a=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("The sum of the digits of the number 1234 is : "+SumofDigits(a)); */

// Task 5
/* void IncrementArrayElements(ref int[] nums, ref int a)
{
    for (int i = 0; i < a; i++)
    {
        System.Console.Write((nums[i]+a)+" ");
    }
}
int a=Convert.ToInt32(Console.ReadLine());
int[] nums=new int[a];
for (int i = 0; i < a; i++)
{
    nums[i]=Convert.ToInt32(Console.ReadLine());   
}
IncrementArrayElements(ref nums, ref a); */

// Task 6
/* void Swap(ref int a, ref int b)
{
    int s=a;
    a=b;
    b=s;
    System.Console.WriteLine("x = " + a);
    System.Console.WriteLine("y = " + b);
}
System.Console.Write("x = ");
int a=Convert.ToInt32(Console.ReadLine());
System.Console.Write("y = ");
int b=Convert.ToInt32(Console.ReadLine());
Swap(ref a, ref b); */

// Task 7
/* int sumDigit(int a)
{
    if(a<=0)return a;
    return a%10+sumDigit(a/10);
} 
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
int c=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine(sumDigit(a));
System.Console.WriteLine(sumDigit(b));
System.Console.WriteLine(sumDigit(c)); */

// Task 8
void repetition(string a, int b)
{
    
    for (int i = 1; i <= b; i++)
    {
        System.Console.Write(a);
    }
}
string a=Console.ReadLine();
int b=Convert.ToInt32(Console.ReadLine());
string c=Console.ReadLine();
int d=Convert.ToInt32(Console.ReadLine());
string x=Console.ReadLine();
int y=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine(a, b);
System.Console.WriteLine(c, d);
System.Console.WriteLine(x, y);

repetition(a, b);

/* string repetition(string a, int b)
{
    if(b==0) return a;
    return a * repetition(a+(b-1));
}
string a=Console.ReadLine();
int b=Convert.ToInt32(Console.ReadLine());
string c=Console.ReadLine();
int d=Convert.ToInt32(Console.ReadLine());
string x=Console.ReadLine();
int y=Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine(a, b);
System.Console.WriteLine(c, d);
System.Console.WriteLine(x, y); */