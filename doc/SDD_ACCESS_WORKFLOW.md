---
title: "NATO - CMS: Access Workflow"
---

# NATO - CMS: Access Workflow
```
graph TB

A(Start)

AA[NATO]
A-->|Choose Working Entity<br>NATO|AA

AAA[NHQC3S]
AAAA{TDL CaT<br>Group Manager<br>Exists?}
AAAB[<u>Available User Types</u><br>Group Manager<br>User]
AAAC[<u>Available User Types</u><br>Group Manager<br>-]
AAAD[<u>Approval</u><br>Skipped]
AAAE[<u>Approval</u><br>Skipped]
AAAF[<u>Activation</u><br>TDL CaT<br>Group Manager]
AAAG[<u>Activation</u><br>Super User]
AA-->|Choose NATO Organisation<br>NHQC3S|AAA
AAA-->|<b>Add Group Only</b><br>Choose Group<br>TDL CaT|AAAB
AAA-->|<b>Request Access Only</b><br>Choose Support Staff<br>DLSS - TDL CaT|AAAA
AAAA-->|Yes|AAAB
AAAA-->|No|AAAC
AAAB-->AAAD
AAAD-->AAAF
AAAC-->AAAE
AAAE-->AAAG
AAA-->|<b>Activate Group Only</b><br>Choose Group<br>TDL CaT|AAAC


AAB[NATO Body<br>ACO]
AABA{TDL CaT<br>Body HoD<br>Exists?}
AABB[<u>Available User Types</u><br>Body HoD<br>User]
AABC[<u>Available User Types</u><br>Body HoD<br>-]
AABD[<u>Approval</u><br>TDL CaT<br>Body HoD]
AABE[<u>Approval</u><br>Skipped]
AABF[<u>Activation</u><br>TDL CaT<br>Group Manager]
AA-->|Choose NATO Organisation<br>NATO Body: ACO|AAB
AAB-->|Choose Group<br>TDL CaT|AABA
AABA-->|Yes|AABB
AABA-->|No|AABC
AABB-->AABD
AABD-->AABF
AABC-->AABE
AABE-->AABF


AAC[NATO Agency<br>HQ JFC Naples]
AACA[<u>Available User Types</u><br>User]
AACB{TDL CaT<br>Body HoD<br>Exists?}
AACC[<u>Approval</u><br>TDL CaT<br>Body HoD]
AACD[<u>Activation</u><br>TDL CaT<br>Group Manager]
AACE[<u>Notify</u><br>TDL CaT<br>Group Manager]
AA-->|Choose NATO Organisation<br>NATO Agency: HQ JFC Naples|AAC
AAC-->|Choose Group<br>TDL CaT|AACA
AACA-->AACB
AACB-->|Yes|AACC
AACB-->|No|AACE
AACE-->|Wait for Body HoD<br>to exist|AACC
AACC-->AACD


AB[National]
ABA{TDL CaT<br>National HoD<br>Exists?}
ABB[<u>Available User Types</u><br>National HoD<br>User]
ABC[<u>Available User Types</u><br>National HoD<br>-]
ABD[<u>Approval</u><br>TDL CaT<br>National HoD]
ABE[<u>Approval</u><br>Skipped]
ABF[<u>Activation</u><br>TDL CaT<br>Group Manager]
A-->|Choose Working Entity<br>National|AB
AB-->|Choose Group<br>TDL CaT|ABA
ABA-->|Yes|ABB
ABA-->|No|ABC
ABB-->ABD
ABD-->ABF
ABC-->ABE
ABE-->ABF


AC[Industry]
ACA[<u>Available User Types</u><br>User]
ACB{TDL CaT<br>National HoD<br>Exists?}
ACC[<u>Approval</u><br>TDL CaT<br>National HoD]
ACD[<u>Activation</u><br>TDL CaT<br>Group Manager]
ACE[<u>Notify</u><br>TDL CaT<br>Group Manager]
A-->|Choose Working Entity<br>Industry|AC
AC-->|Choose Group<br>TDL CaT|ACA
ACA-->ACB
ACB-->|Yes|ACC
ACB-->|No|ACE
ACE-->|Wait for National HoD<br>to exist|ACC
ACC-->ACD
```
