namespace DS9.Domain;

public sealed record Transfer(string Reference,string Sku,string From,string To,int Quantity);
public sealed class Warehouse {
 private readonly object gate=new();
 private readonly Dictionary<(string,string),int> balances=new();
 private readonly Dictionary<string,Transfer> transfers=new(StringComparer.Ordinal);
 private static string Key(string s){ArgumentException.ThrowIfNullOrWhiteSpace(s);return s.Trim().ToUpperInvariant();}
 public int Balance(string sku,string location){lock(gate)return balances.GetValueOrDefault((Key(sku),Key(location)));}
 public void Receive(string sku,string location,int quantity){
  if(quantity<=0)throw new ArgumentOutOfRangeException(nameof(quantity));var k=(Key(sku),Key(location));
  lock(gate)balances[k]=checked(balances.GetValueOrDefault(k)+quantity);
 }
 public bool Move(Transfer t){
  var m=new Transfer(Key(t.Reference),Key(t.Sku),Key(t.From),Key(t.To),t.Quantity);
  if(m.From==m.To||m.Quantity<=0)throw new ArgumentException("Invalid transfer");
  lock(gate){
   if(transfers.TryGetValue(m.Reference,out var existing)){if(existing!=m)throw new InvalidOperationException("Reference conflict");return false;}
   var from=(m.Sku,m.From);var to=(m.Sku,m.To);int available=balances.GetValueOrDefault(from);
   if(available<m.Quantity)throw new InvalidOperationException("Insufficient stock");
   int next=checked(balances.GetValueOrDefault(to)+m.Quantity);
   balances[from]=available-m.Quantity;balances[to]=next;transfers.Add(m.Reference,m);return true;
  }
 }
}
