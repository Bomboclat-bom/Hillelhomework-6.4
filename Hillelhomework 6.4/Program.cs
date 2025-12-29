int[] array = { 1, 2, 3, 4, 5 };
int skip = 0;
for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine(array[i]);
}
Console.WriteLine("Write index of elements to delete: ");
skip = Convert.ToInt32(Console.ReadLine());
int[] newArray = new int[array.Length - 1];
Console.WriteLine("New array: ");
int k = 0;
for (int i = 0; i < array.Length; i++)
{

    if (skip == i)
    {

        continue;

    }
    else
    {
        newArray[k] = array[i];
        k++;
    }
}
for (int i = 0; i < newArray.Length; i++)
{
    Console.WriteLine(newArray[i]);
}