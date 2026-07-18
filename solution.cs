using System.Collections.Generic;

public class Deadfish
{
  public static int[] Parse(string data)
  {
    int value = 0;
    List<int> result = new List<int> {};
    foreach (char item in data){
      switch(item){
          case 'i':
            value += 1;
            break;
          case 'd':
            value -= 1;
            break;
          case 's':
            value = value * value;
            break;
          case 'o':
            result.Add(value);
            break;
          default:
            break;
      }
    }
    return result.ToArray();
  }
}
