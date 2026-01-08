//Class task-1
/*
 int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
 
for(int i=0;i<a;i++)
{
   if(arr[i]%5==0 || arr[i]%3==0 || arr[i] % 8 == 0)
    {
        Console.Write(arr[i]+" ");
    }

}
*/
//Clastask-2
/*
 int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int cnt=0 ;

for(int i=0;i<a;i++)
{
    if (arr[i] > 0)
    {
        cnt++;
    }

}
Console.Write(cnt);
*/
//Class task-3
/*
 int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
bool th=false;
for(int i=0;i<a;i++)
{
    if (arr[i] % 3 == 0)
    {
        Console.Write(arr[i]+" ");
        th=true;

    }

}
if (th == false)
{
    Console.Write("NO");
}
*/
//Task-4
/*
 int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int end= arr[0];
for(int i=0;i<a-1;i++)
{
   arr[i]=arr[i+1];
    
}
arr[a-1]=end;
for(int i=0;i<a;i++)
{
   Console.Write(arr[i]+" ");

}
*/
 






//Hometask-1
/*

using System;

public class MainClass
{
    public static void Main()
    {
       int a=Convert.ToInt32(Console.ReadLine());
       int [] arr= new int [a];
        for(int i=0;i<a;i++)
        {
            arr[i]=Convert.ToInt32(Console.ReadLine());
                
        }
         for(int i=0;i<a;i+=2)
        {
            Console.Write(arr[i]+" ");
                
        }
    }
}

*/
//Hometask-2
/*
int a=Convert.ToInt32(Console.ReadLine());
int [] arr= new int [a];
 for(int i=0;i<a;i++)
 {
     arr[i]=Convert.ToInt32(Console.ReadLine());

 }
 int c=Convert.ToInt32(Console.ReadLine());//2
 int b=Convert.ToInt32(Console.ReadLine());//4
 for(int i=4;i>=2;i--)
 {
     Console.Write(arr[i]+" ");
     //arr[4] arr[3] arr[2]

 }
 */
//Home taask 3
/*
int a=Convert.ToInt32(Console.ReadLine());
int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int box=0;
for(int i=1;i<a;i++)
{
    if( arr[i]<arr[0])
    {
        box=i;//1 2 5 4 9 
    }


}
Console.Write(box);
*/
//Home-Task 4
/*
int a=Convert.ToInt32(Console.ReadLine());
int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int cnt=0;
for(int i=0;i<a;i++)
{
   int found=0;
      for(int j=0;j<i;j++)
         {
           if(arr[i]==arr[j])
           {
               found=1;
               break;
           }

          }
       if(found==0){
       cnt++;
       }

}
Console.Write(cnt);
*/
//Hometask-5
/*
   int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int b=Convert.ToInt32(Console.ReadLine());
int place=1;
for(int i=0;i<a;i++)
{
    if(b<=arr[i])   
    {
        place++;
    }
    else
    {
        break;
    }

}
Console.Write(place);
*/
//Hometask-6
/*
int a = Convert.ToInt32(Console.ReadLine());
string[] arr = new string[a];

for (int i = 0; i < a; i++)
{
    arr[i] = Console.ReadLine();
}
string  b = Console.ReadLine() ?? "";
bool there = false;
for (int i = 0; i < a; i++)
{
    if (arr[i] == b)
    {
     Console.Write("YES");
     there=true;
    }
}
if (there == false)
{
    Console.Write("NO");
}
*/
//Hometask-7
/*
  int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
for(int i=0;i<a;i++)
{
   for(int j = 0; j < a; j++)
    {
        
        if (arr[i] < arr[j])
        {
            int box=arr[i];
            arr[i]=arr[j];
            arr[j]=box;

        }
    }
   

}
for(int i = 0; i < a; i++)
{
    Console.Write(arr[i]+" ");
}

*/
//Hometask-8
/*
   int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
for(int i = 0; i < a; i++)
{ 
    int cnt=0;
    for(int j = 0; j < a; j++)
    {
        
        if (arr[i] == arr[j])
        {
          cnt++;

        }
       
    }
    if (cnt > 1)
    {
        Console.Write(arr[i]+" ");
    }
  
}
*/
//Hometask -9
/*
 int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
for(int i = 0; i < a; i++)
{ 
    int cnt=0;
    for(int j = 0; j < a; j++)
    {
        
        if (arr[i] == arr[j])
        {
          cnt++;

        }
       
    }
    if (cnt == 1)
    {
        Console.Write(arr[i]+" ");
    }
    

}
*/





//HomeTask10
/*
  int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int b=0;
int c=0;
int flag=0;
for(int i=0;i<a-1;i++)
{
    if((arr[i]<0 && arr[i+1]<0)||(arr[i]>0 && arr[i + 1] > 0))
    {
        b=arr[i];
        c=arr[i+1];
        flag=1;
    }

}
if (flag == 1)
    {
        Console.WriteLine($"{b} {c}");
    }
    */
    //Hometask-11
    /*
    int a=Convert.ToInt32(Console.ReadLine());
   int [] arr= new int [a];
for(int i=0;i<a;i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());

}
int max=arr[0];
int min=arr[0];
for(int i=0;i<a;i++)
{
    if (arr[i] > max)
    {
        max=arr[i];
    }
    if (arr[i] < min)
    {
        min=arr[i];
    }

}
Console.Write($"{max} {min}");
*/






