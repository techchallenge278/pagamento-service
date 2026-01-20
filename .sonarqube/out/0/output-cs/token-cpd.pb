◊
jD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\ValueObjects\PagamentoStatus.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
ValueObjects '
;' (
public 
enum 
PagamentoStatus 
{ 
Pending 
= 
$num 
, 
Approved 
= 
$num 
, 
Rejected 
= 
$num 
, 
	Cancelled 
= 
$num 
} Ò
mD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Shared\Repositories\IRepository.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
Shared !
.! "
Repositories" .
;. /
public 
	interface 
IRepository 
< 
T 
> 
where  %
T& '
:( )
class* /
,/ 0
IEntity1 8
{		 
Task

 
<

 	
T

	 

?


 
>

 
GetByIdAsync

 
(

 
Guid

 
id

 !
,

! "
CancellationToken

# 4
cancellationToken

5 F
=

G H
default

I P
)

P Q
;

Q R
Task 
< 	
IEnumerable	 
< 
T 
> 
> 
GetAllAsync $
($ %
int% (

pageNumber) 3
=4 5
$num6 7
,7 8
int9 <
pageSize= E
=F G
$numH J
,J K
CancellationTokenL ]
cancellationToken^ o
=p q
defaultr y
)y z
;z {
Task 
< 	
T	 

>
 
CreateAsync 
( 
T 
entity  
,  !
CancellationToken" 3
cancellationToken4 E
=F G
defaultH O
)O P
;P Q
Task 
UpdateAsync	 
( 
T 
entity 
, 
CancellationToken 0
cancellationToken1 B
=C D
defaultE L
)L M
;M N
Task 
DeleteAsync	 
( 
T 
entity 
, 
CancellationToken 0
cancellationToken1 B
=C D
defaultE L
)L M
;M N
} ‹
oD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Shared\Exceptions\DomainException.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
Shared !
.! "

Exceptions" ,
;, -
public 
class 
DomainException 
: 
	Exception (
{ 
public 

DomainException 
( 
string !
message" )
)) *
:+ ,
base- 1
(1 2
message2 9
)9 :
{		 
}

 
public 

DomainException 
( 
string !
message" )
,) *
	Exception+ 4
innerException5 C
)C D
:E F
baseG K
(K L
messageL S
,S T
innerExceptionU c
)c d
{ 
} 
} É
eD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Shared\Entities\IEntity.cs
	namespace 	
	Pegamento
 
. 
Domain 
. 
Shared !
.! "
Entities" *
;* +
public 
	interface 
IEntity 
{ 
Guid 
Id	 
{ 
get 
; 
} 
DateTime		 
	CreatedAt		 
{		 
get		 
;		 
}		 
DateTime

 
?

 
	UpdatedAt

 
{

 
get

 
;

 
}

  
void 
SetUpdatedAt	 
( 
) 
; 
} …
dD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Shared\Entities\Entity.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
Shared !
.! "
Entities" *
;* +
public		 
abstract		 
class		 
Entity		 
:		 
IEntity		 &
{

 
public 

Guid 
Id 
{ 
get 
; 
	protected #
set$ '
;' (
}) *
public 

DateTime 
	CreatedAt 
{ 
get  #
;# $
	protected% .
set/ 2
;2 3
}4 5
public 

DateTime 
? 
	UpdatedAt 
{  
get! $
;$ %
	protected& /
set0 3
;3 4
}5 6
	protected 
Entity 
( 
) 
{ 
Id 

= 
Guid 
. 
NewGuid 
( 
) 
; 
	CreatedAt 
= 
DateTime 
. 
UtcNow #
;# $
} 
public 

void 
SetUpdatedAt 
( 
) 
{ 
	UpdatedAt 
= 
DateTime 
. 
UtcNow #
;# $
} 
public 

override 
bool 
Equals 
(  
object  &
?& '
obj( +
)+ ,
{ 
if 

( 
obj 
is 
not 
Entity 
other #
)# $
return 
false 
; 
if 

( 
ReferenceEquals 
( 
this  
,  !
other" '
)' (
)( )
return   
true   
;   
if"" 

("" 
GetType"" 
("" 
)"" 
!="" 
other"" 
."" 
GetType"" &
(""& '
)""' (
)""( )
return## 
false## 
;## 
return%% 
Id%% 
==%% 
other%% 
.%% 
Id%% 
;%% 
}&& 
public(( 

override(( 
int(( 
GetHashCode(( #
(((# $
)(($ %
{)) 
return** 
Id** 
.** 
GetHashCode** 
(** 
)** 
;**  
}++ 
},, Å
gD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Service\IPagamentoService.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
Service "
{ 
public 

	interface 
IPagamentoService &
{ 
Task 
< 
( 
string 
	QrCodeUrl 
, 
string  &
PreferenceId' 3
)3 4
>4 5
GenerateQrCodeAsync6 I
(I J
GuidJ N
pedidoIdO W
,W X
decimalY `
amounta g
)g h
;h i
Task 
< 
bool 
>  
VerifyPagamentoAsync '
(' (
string( .
preferenceId/ ;
); <
;< =
} 
} å
pD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Repositories\IPagamentoRepository .cs
	namespace

 	
	Pagamento


 
.

 
Domain

 
.

 
Repositories

 '
{ 
public 

	interface  
IPagamentoRepository )
:* +
IRepository, 7
<7 8
PagamentoEntity8 G
>G H
{ 
Task 
< 
IEnumerable 
< 
PagamentoEntity (
>( )
>) *
GetByStatusAsync+ ;
(; <
PagamentoStatus< K
statusL R
,R S
intT W

pageNumberX b
=c d
$nume f
,f g
inth k
pageSizel t
=u v
$numw y
,y z
CancellationToken	{ å
cancellationToken
ç û
=
ü †
default
° ®
)
® ©
;
© ™
Task 
< 
PagamentoEntity 
? 
> "
GetByPreferenceIdAsync 5
(5 6
string6 <
preferenceId= I
,I J
CancellationTokenK \
cancellationToken] n
=o p
defaultq x
)x y
;y z
Task 
< 
PagamentoEntity 
? 
> 
GetByPedidoIdAsync 1
(1 2
Guid2 6
pedidoId7 ?
,? @
CancellationTokenA R
cancellationTokenS d
=e f
defaultg n
)n o
;o p
} 
} ú3
`D:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Domain\Entities\Pagamento.cs
	namespace 	
	Pagamento
 
. 
Domain 
. 
Entities #
{ 
public 

class 
	Pagamento 
: 
Entity #
{ 
public		 
Guid		 
PedidoId		 
{		 
get		 "
;		" #
private		$ +
set		, /
;		/ 0
}		1 2
public

 
decimal

 
Amount

 
{

 
get

  #
;

# $
private

% ,
set

- 0
;

0 1
}

2 3
public 
PagamentoStatus 
Status %
{& '
get( +
;+ ,
private- 4
set5 8
;8 9
}: ;
public 
string 
? 
QrCode 
{ 
get  #
;# $
private% ,
set- 0
;0 1
}2 3
public 
string 
? 
PreferenceId #
{$ %
get& )
;) *
private+ 2
set3 6
;6 7
}8 9
public 
string 
? 
PagamentoId "
{# $
get% (
;( )
private* 1
set2 5
;5 6
}7 8
public 
DateTime 
? 
PaidAt 
{  !
get" %
;% &
private' .
set/ 2
;2 3
}4 5
private 
	Pagamento 
( 
) 
{ 
} 
private 
	Pagamento 
( 
Guid 
pedidoId '
,' (
decimal) 0
amount1 7
)7 8
{ 	
Id 
= 
Guid 
. 
NewGuid 
( 
) 
;  
PedidoId 
= 
pedidoId 
;  
Amount 
= 
amount 
; 
Status 
= 
PagamentoStatus $
.$ %
Pending% ,
;, -
	CreatedAt 
= 
DateTime  
.  !
UtcNow! '
;' (
} 	
public 
static 
	Pagamento 
Create  &
(& '
Guid' +
pedidoId, 4
,4 5
decimal6 =
amount> D
)D E
{ 	
if 
( 
pedidoId 
== 
Guid  
.  !
Empty! &
)& '
throw 
new 
ArgumentException +
(+ ,
$str, I
)I J
;J K
if!! 
(!! 
amount!! 
<=!! 
$num!! 
)!! 
throw"" 
new"" 
ArgumentException"" +
(""+ ,
$str"", L
)""L M
;""M N
return$$ 
new$$ 
	Pagamento$$  
($$  !
pedidoId$$! )
,$$) *
amount$$+ 1
)$$1 2
;$$2 3
}%% 	
public'' 
void'' 
	SetQrCode'' 
('' 
string'' $
qrCode''% +
)''+ ,
{(( 	
if)) 
()) 
string)) 
.)) 
IsNullOrWhiteSpace)) )
())) *
qrCode))* 0
)))0 1
)))1 2
throw** 
new** 
ArgumentException** +
(**+ ,
$str**, G
)**G H
;**H I
QrCode,, 
=,, 
qrCode,, 
;,, 
SetUpdatedAt-- 
(-- 
)-- 
;-- 
}.. 	
public00 
void00 
SetPreferenceId00 #
(00# $
string00$ *
preferenceId00+ 7
)007 8
{11 	
if22 
(22 
string22 
.22 
IsNullOrWhiteSpace22 )
(22) *
preferenceId22* 6
)226 7
)227 8
throw33 
new33 
ArgumentException33 +
(33+ ,
$str33, M
)33M N
;33N O
PreferenceId55 
=55 
preferenceId55 '
;55' (
SetUpdatedAt66 
(66 
)66 
;66 
}77 	
public99 
void99 
Confirm99 
(99 
string99 "
pagamentoId99# .
)99. /
{:: 	
if;; 
(;; 
Status;; 
!=;; 
PagamentoStatus;; )
.;;) *
Pending;;* 1
);;1 2
throw<< 
new<< %
InvalidOperationException<< 3
(<<3 4
$"== 
$str== D
{==D E
Status==E K
}==K L
"==L M
)==M N
;==N O
if?? 
(?? 
string?? 
.?? 
IsNullOrWhiteSpace?? )
(??) *
pagamentoId??* 5
)??5 6
)??6 7
throw@@ 
new@@ 
ArgumentException@@ +
(@@+ ,
$str@@, L
)@@L M
;@@M N
StatusBB 
=BB 
PagamentoStatusBB $
.BB$ %
ApprovedBB% -
;BB- .
PagamentoIdCC 
=CC 
pagamentoIdCC %
;CC% &
PaidAtDD 
=DD 
DateTimeDD 
.DD 
UtcNowDD $
;DD$ %
SetUpdatedAtEE 
(EE 
)EE 
;EE 
}FF 	
publicHH 
voidHH 
RejectHH 
(HH 
stringHH !
?HH! "
reasonHH# )
=HH* +
nullHH, 0
)HH0 1
{II 	
ifJJ 
(JJ 
StatusJJ 
!=JJ 
PagamentoStatusJJ )
.JJ) *
PendingJJ* 1
)JJ1 2
throwKK 
newKK %
InvalidOperationExceptionKK 3
(KK3 4
$"LL 
$strLL C
{LLC D
StatusLLD J
}LLJ K
"LLK L
)LLL M
;LLM N
StatusNN 
=NN 
PagamentoStatusNN $
.NN$ %
RejectedNN% -
;NN- .
SetUpdatedAtOO 
(OO 
)OO 
;OO 
}PP 	
}QQ 
}RR 