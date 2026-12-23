using FinancialCrm;
using System.Globalization;
int passed = 0;
void Check(bool condition,string title) {
    if(!condition) throw new Exception("FAILED: "+title);
    Console.WriteLine("PASS: "+title); passed++;
}
void Reject(Action action,string title) {
    try { action(); } catch(InvalidOperationException) { Check(true,title); return; }
    throw new Exception("FAILED: "+title);
}
var en=CultureInfo.GetCultureInfo("en-US");
var tr=CultureInfo.GetCultureInfo("tr-TR");
Check(DomainRules.Amount("12.34",en)==12.34m,"English decimal");
Check(DomainRules.Amount("12,34",tr)==12.34m,"Turkish decimal");
Reject(()=>DomainRules.Amount("12,34",en),"Reject ambiguous grouping");
Reject(()=>DomainRules.Amount("-10",en),"Reject negative amount");
Reject(()=>DomainRules.Amount("0",en),"Reject zero amount");
Reject(()=>DomainRules.Amount("1.001",en),"Reject fractional cent");
Reject(()=>DomainRules.Amount("invalid",en),"Reject invalid amount");
Reject(()=>DomainRules.Amount("10000000000000000",en),"Reject amount overflow");
Check(DomainRules.Signed("Yatırma",100m)==100m,"Deposit");
Check(DomainRules.Signed("Gelen Havale",100m)==100m,"Incoming transfer");
Check(DomainRules.Signed("Çekme",100m)==-100m,"Withdrawal");
Check(DomainRules.Signed("Giden Havale",100m)==-100m,"Outgoing transfer");
Reject(()=>DomainRules.Signed("unknown",100m),"Reject unknown type");
Reject(()=>DomainRules.Signed("Çekme",-100m),"Reject negative debit");
Check(DomainRules.Apply(100m,-40m)==60m,"Apply transaction");
Reject(()=>DomainRules.Apply(100m,-101m),"Insufficient balance");
Reject(()=>DomainRules.Apply(DomainRules.MaxMoney,1m),"Balance overflow");
Check(DomainRules.Replace(125m,25m,40m)==140m,"Update deposit");
Check(DomainRules.Replace(80m,-20m,-30m)==70m,"Update debit");
Check(DomainRules.Replace(60m,-40m,10m)==110m,"Withdrawal to deposit");
Check(DomainRules.Replace(10m,100m,100m)==10m,"Unchanged historical deposit");
Reject(()=>DomainRules.Replace(10m,100m,50m),"Reject overdrawing replacement");
Check(DomainRules.Apply(100m,-DomainRules.Signed("Çekme",30m))==130m,"Delete withdrawal reverses debit");
Check(DomainRules.Apply(100m,-DomainRules.Signed("Yatırma",30m))==70m,"Delete deposit reverses credit");
Reject(()=>DomainRules.Apply(5m,-DomainRules.Signed("Yatırma",30m)),"Reject overdrawing delete");
Check(DomainRules.Text("  Rent  ","Title")=="Rent","Trim title");
Reject(()=>DomainRules.Text(" ","Title"),"Empty title");
Reject(()=>DomainRules.Text(new string('a',51),"Title"),"Oversized title");
Check(DomainRules.Id("42")==42,"Record ID");
Reject(()=>DomainRules.Id("invalid"),"Invalid ID");
Reject(()=>DomainRules.Id("-1"),"Negative ID");
var hash=Passwords.Hash("secret-test-password");
Check(Passwords.IsHashed(hash),"Recognize hash");
Check(hash!="secret-test-password"&&hash.Length<=200,"Password storage");
Check(Passwords.Verify("secret-test-password",hash),"Correct password");
Check(!Passwords.Verify("wrong-password",hash),"Wrong password");
Check(hash!=Passwords.Hash("secret-test-password"),"Random salt");
Check(!Passwords.Verify("some-password","pbkdf2-sha256$broken"),"Malformed hash");
Check(Passwords.Verify("old","old"),"Legacy account verification");
Check(!Passwords.Verify("wrong","old"),"Reject legacy wrong password");
var upgraded=Passwords.UpgradeLegacy("old");
Check(Passwords.IsHashed(upgraded)&&Passwords.Verify("old",upgraded),"Legacy password upgrade");
Reject(()=>Passwords.Hash("too short"),"New password minimum length");
Console.WriteLine($"Passed {passed} tests.");
