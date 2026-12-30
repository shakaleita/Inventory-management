using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var w=new Warehouse();w.Receive("SKU","A",10);var t=new Transfer("T1","SKU","A","B",4);Check(w.Move(t));Check(!w.Move(t));Check(w.Balance("SKU","A")==6&&w.Balance("SKU","B")==4);Reject(()=>w.Move(t with{Quantity=3}));Reject(()=>w.Move(t with{Reference="T2",Quantity=7}));Reject(()=>w.Move(t with{Reference="T3",To="A"}));Check(w.Balance("SKU","A")==6&&w.Balance("SKU","B")==4);
Console.WriteLine($"PASS: {passed} domain assertions");
