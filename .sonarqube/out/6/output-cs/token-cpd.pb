Â
pD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Services\IPedidoServiceClient.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Services  (
;( )
public 
	interface  
IPedidoServiceClient %
{ 
Task 
< 	
bool	 
> #
UpdatePedidoStatusAsync &
(& '
Guid' +
orderId, 3
,3 4
string5 ;
status< B
,B C
CancellationTokenD U
cancellationTokenV g
=h i
defaultj q
)q r
;r s
} ›#
yD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Queries\GetPagamentoStatusQueryHandler.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Queries  '
;' (
public 
class *
GetPagamentoStatusQueryHandler +
:, -
IRequestHandler. =
<= >#
GetPagamentoStatusQuery> U
,U V)
GetPagamentoStatusQueryResultW t
>t u
{ 
private 
readonly  
IPagamentoRepository ) 
_pagamentoRepository* >
;> ?
private 
readonly 
ILogger 
< *
GetPagamentoStatusQueryHandler ;
>; <
_logger= D
;D E
public 
*
GetPagamentoStatusQueryHandler )
() * 
IPagamentoRepository 
pagamentoRepository 0
,0 1
ILogger 
< *
GetPagamentoStatusQueryHandler .
>. /
logger0 6
)6 7
{  
_pagamentoRepository 
= 
pagamentoRepository 2
;2 3
_logger 
= 
logger 
; 
} 
public 

async 
Task 
< )
GetPagamentoStatusQueryResult 3
>3 4
Handle5 ;
(; <#
GetPagamentoStatusQuery< S
requestT [
,[ \
CancellationToken] n
cancellationToken	o €
)
€ 
{ 
_logger 
. 
LogInformation 
( 
$str T
,T U
requestV ]
.] ^
PedidoId^ f
)f g
;g h
var 
	pagamento 
= 
await  
_pagamentoRepository 2
.2 3
GetByPedidoIdAsync3 E
(E F
requestF M
.M N
PedidoIdN V
,V W
cancellationTokenX i
)i j
;j k
if 

( 
	pagamento 
== 
null 
) 
{   	
_logger!! 
.!! 

LogWarning!! 
(!! 
$str!! P
,!!P Q
request!!R Y
.!!Y Z
PedidoId!!Z b
)!!b c
;!!c d
return"" 
new"" )
GetPagamentoStatusQueryResult"" 4
{## 
Success$$ 
=$$ 
false$$ 
,$$  
Error%% 
=%% 
$"%% 
$str%% A
{%%A B
request%%B I
.%%I J
PedidoId%%J R
}%%R S
"%%S T
,%%T U
PedidoId&& 
=&& 
request&& "
.&&" #
PedidoId&&# +
}'' 
;'' 
}(( 	
_logger** 
.** 
LogInformation** 
(** 
$str** c
,**c d
	pagamento++ 
.++ 
Id++ 
,++ 
	pagamento++ #
.++# $
Status++$ *
)++* +
;+++ ,
return-- 
new-- )
GetPagamentoStatusQueryResult-- 0
{.. 	
Success// 
=// 
true// 
,// 
PagamentoId00 
=00 
	pagamento00 #
.00# $
Id00$ &
,00& '
PedidoId11 
=11 
	pagamento11  
.11  !
PedidoId11! )
,11) *
Status22 
=22 
	pagamento22 
.22 
Status22 %
.22% &
ToString22& .
(22. /
)22/ 0
,220 1
Amount33 
=33 
	pagamento33 
.33 
Amount33 %
,33% &
QrCode44 
=44 
	pagamento44 
.44 
QrCode44 %
,44% &
PreferenceId55 
=55 
	pagamento55 $
.55$ %
PreferenceId55% 1
,551 2
PagamentoIdGateway66 
=66  
	pagamento66! *
.66* +
PagamentoId66+ 6
,666 7
	CreatedAt77 
=77 
	pagamento77 !
.77! "
	CreatedAt77" +
,77+ ,
PaidAt88 
=88 
	pagamento88 
.88 
PaidAt88 %
}99 	
;99	 

}:: 
};; ‘
rD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Queries\GetPagamentoStatusQuery.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Queries  '
;' (
public 
class #
GetPagamentoStatusQuery $
:% &
IRequest' /
</ 0)
GetPagamentoStatusQueryResult0 M
>M N
{		 
public 

Guid 
PedidoId 
{ 
get 
; 
set  #
;# $
}% &
} 
public 
class )
GetPagamentoStatusQueryResult *
{ 
public 

bool 
Success 
{ 
get 
; 
set "
;" #
}$ %
public 

string 
? 
Error 
{ 
get 
; 
set  #
;# $
}% &
public"" 

Guid"" 
?"" 
PagamentoId"" 
{"" 
get"" "
;""" #
set""$ '
;""' (
}"") *
public'' 

Guid'' 
PedidoId'' 
{'' 
get'' 
;'' 
set''  #
;''# $
}''% &
public,, 

string,, 
?,, 
Status,, 
{,, 
get,, 
;,,  
set,,! $
;,,$ %
},,& '
public11 

decimal11 
?11 
Amount11 
{11 
get11  
;11  !
set11" %
;11% &
}11' (
public66 

string66 
?66 
QrCode66 
{66 
get66 
;66  
set66! $
;66$ %
}66& '
public;; 

string;; 
?;; 
PreferenceId;; 
{;;  !
get;;" %
;;;% &
set;;' *
;;;* +
};;, -
public@@ 

string@@ 
?@@ 
PagamentoIdGateway@@ %
{@@& '
get@@( +
;@@+ ,
set@@- 0
;@@0 1
}@@2 3
publicEE 

DateTimeEE 
?EE 
	CreatedAtEE 
{EE  
getEE! $
;EE$ %
setEE& )
;EE) *
}EE+ ,
publicJJ 

DateTimeJJ 
?JJ 
PaidAtJJ 
{JJ 
getJJ !
;JJ! "
setJJ# &
;JJ& '
}JJ( )
}KK †
iD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Events\IEventPublisher.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Events  &
{ 
public		 

	interface		 
IEventPublisher		 $
{

 
Task +
PublishPagamentoConfirmadoAsync ,
(, -
Guid- 1
pedidoId2 :
): ;
;; <
Task '
PublishPagamentoFalhouAsync (
(( )
Guid) -
pedidoId. 6
)6 7
;7 8
} 
} Ê

hD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Events\EventPublisher.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Events  &
{ 
public		 

class		 
EventPublisher		 
:		  !
IEventPublisher		" 1
{

 
public 
Task +
PublishPagamentoConfirmadoAsync 3
(3 4
Guid4 8
pedidoId9 A
)A B
{ 	
Console 
. 
	WriteLine 
( 
$"  
$str  J
{J K
pedidoIdK S
}S T
"T U
)U V
;V W
return 
Task 
. 
CompletedTask %
;% &
} 	
public 
Task '
PublishPagamentoFalhouAsync /
(/ 0
Guid0 4
pedidoId5 =
)= >
{ 	
Console 
. 
	WriteLine 
( 
$"  
$str  F
{F G
pedidoIdG O
}O P
"P Q
)Q R
;R S
return 
Task 
. 
CompletedTask %
;% &
} 	
} 
} â
jD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\DTOs\ProcessCheckoutDto.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
DTOs  $
{ 
internal		 
class		 
ProcessCheckoutDto		 %
{

 
} 
} “
kD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\DTOs\ConfirmPagamentoDto.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
DTOs  $
{ 
public 

class 
ConfirmPagamentoDto $
{% &
public 
string 
? 
PreferenceId #
{$ %
get& )
;) *
set+ .
;. /
}0 1
public 
string 
? 
QrCode 
{ 
get  #
;# $
set% (
;( )
}* +
public 
bool 
IsValid 
=> 
!  
string  &
.& '
IsNullOrWhiteSpace' 9
(9 :
PreferenceId: F
)F G
||H J
!K L
stringL R
.R S
IsNullOrWhiteSpaceS e
(e f
QrCodef l
)l m
;m n
public 
decimal 
Valor 
{ 
get "
;" #
set$ '
;' (
}) *
} 
public 

class '
ConfirmPagamentoResponseDto ,
{   
public$$ 
Guid$$ 
OrderId$$ 
{$$ 
get$$ !
;$$! "
set$$# &
;$$& '
}$$( )
public)) 
string)) 
Status)) 
{)) 
get)) "
;))" #
set))$ '
;))' (
}))) *
=))+ ,
string))- 3
.))3 4
Empty))4 9
;))9 :
public.. 
decimal.. 
TotalAmount.. "
{..# $
get..% (
;..( )
set..* -
;..- .
}../ 0
public33 
DateTime33 
ConfirmedAt33 #
{33$ %
get33& )
;33) *
set33+ .
;33. /
}330 1
public88 
bool88 
PaymentConfirmed88 $
{88% &
get88' *
;88* +
set88, /
;88/ 0
}881 2
public== 
string== 
Message== 
{== 
get==  #
;==# $
set==% (
;==( )
}==* +
===, -
string==. 4
.==4 5
Empty==5 :
;==: ;
}>> 
}AA Ã	
fD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\DependencyInjection.cs
	namespace 	
	Pagamento
 
. 
Application 
;  
public 
static 
class 
DependencyInjection '
{		 
public

 

static

 
IServiceCollection

 $
AddApplication

% 3
(

3 4
this

4 8
IServiceCollection

9 K
services

L T
)

T U
{ 
services 
. %
AddValidatorsFromAssembly *
(* +
Assembly+ 3
.3 4 
GetExecutingAssembly4 H
(H I
)I J
)J K
;K L
services 
. 

AddMediatR 
( 
cfg 
=>  "
{ 	
cfg 
. (
RegisterServicesFromAssembly ,
(, -
Assembly- 5
.5 6 
GetExecutingAssembly6 J
(J K
)K L
)L M
;M N
} 	
)	 

;
 
return 
services 
; 
} 
} ö
xD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Common\Exceptions\ValidationException.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Common  &
.& '

Exceptions' 1
;1 2
public 
class 
ValidationException  
:! "
	Exception# ,
{ 
public 

ValidationException 
( 
string %
message& -
)- .
:/ 0
base1 5
(5 6
message6 =
)= >
{ 
} 
public		 

ValidationException		 
(		 
string		 %
message		& -
,		- .
	Exception		/ 8
innerException		9 G
)		G H
:

 	
base


 
(

 
message

 
,

 
innerException

 &
)

& '
{ 
} 
} Ñ
vD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Common\Exceptions\NotFoundException.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Common  &
.& '

Exceptions' 1
;1 2
public 
class 
NotFoundException 
:  
	Exception! *
{ 
public 

NotFoundException 
( 
string #
message$ +
)+ ,
:- .
base/ 3
(3 4
message4 ;
); <
{ 
} 
public		 

NotFoundException		 
(		 
string		 #
name		$ (
,		( )
object		* 0
key		1 4
)		4 5
:

 	
base


 
(

 
$"

 
$str

 
{

 
name

 !
}

! "
$str

" &
{

& '
key

' *
}

* +
$str

+ @
"

@ A
)

A B
{ 
} 
} û-
yD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Commands\ProcessCheckoutCommandHandler.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Commands  (
;( )
public 
class )
ProcessCheckoutCommandHandler *
: 
IRequestHandler 
< "
ProcessCheckoutCommand ,
,, -(
ProcessCheckoutCommandResult. J
>J K
{ 
private 
readonly  
IPagamentoRepository ) 
_pagamentoRepository* >
;> ?
private 
readonly 
IPagamentoService &
_pagamentoService' 8
;8 9
private 
readonly 
ILogger 
< )
ProcessCheckoutCommandHandler :
>: ;
_logger< C
;C D
public 
)
ProcessCheckoutCommandHandler (
(( ) 
IPagamentoRepository 
pagamentoRepository 0
,0 1
IPagamentoService 
pagamentoService *
,* +
ILogger 
< )
ProcessCheckoutCommandHandler -
>- .
logger/ 5
)5 6
{  
_pagamentoRepository 
= 
pagamentoRepository 2
;2 3
_pagamentoService 
= 
pagamentoService ,
;, -
_logger 
= 
logger 
; 
} 
public 

async 
Task 
< (
ProcessCheckoutCommandResult 2
>2 3
Handle4 :
(: ;"
ProcessCheckoutCommand 
request &
,& '
CancellationToken   
cancellationToken   +
)  + ,
{!! 
_logger"" 
."" 
LogInformation"" 
("" 
$str## L
,##L M
request$$ 
.$$ 
PedidoId$$ 
,$$ 
request%% 
.%% 
Amount%% 
)%% 
;%% 
var(( 
existingPayment(( 
=(( 
await))  
_pagamentoRepository)) &
.))& '
GetByPedidoIdAsync))' 9
())9 :
request** 
.** 
PedidoId**  
,**  !
cancellationToken++ !
)++! "
;++" #
if-- 

(-- 
existingPayment-- 
!=-- 
null-- #
)--# $
{.. 	
_logger// 
.// 

LogWarning// 
(// 
$str00 A
,00A B
request11 
.11 
PedidoId11  
)11  !
;11! "
throw44 
new44 
ValidationException44 )
(44) *
$"55 
$str55 7
{557 8
request558 ?
.55? @
PedidoId55@ H
}55H I
"55I J
)55J K
;55K L
}66 	
var99 
	pagamento99 
=99 
	Pagamento:: 
.:: 
Domain:: 
.:: 
Entities:: %
.::% &
	Pagamento::& /
.::/ 0
Create::0 6
(::6 7
request;; 
.;; 
PedidoId;;  
,;;  !
request<< 
.<< 
Amount<< 
)<< 
;<<  
_logger>> 
.>> 
LogInformation>> 
(>> 
$str?? 0
,??0 1
_pagamentoService@@ 
.@@ 
GetType@@ %
(@@% &
)@@& '
.@@' (
FullName@@( 0
)@@0 1
;@@1 2
varCC 
(CC 
qrCodeCC 
,CC 
preferenceIdCC !
)CC! "
=CC# $
awaitDD 
_pagamentoServiceDD #
.DD# $
GenerateQrCodeAsyncDD$ 7
(DD7 8
requestEE 
.EE 
PedidoIdEE  
,EE  !
requestFF 
.FF 
AmountFF 
)FF 
;FF  
	pagamentoHH 
.HH 
	SetQrCodeHH 
(HH 
qrCodeHH "
)HH" #
;HH# $
	pagamentoII 
.II 
SetPreferenceIdII !
(II! "
preferenceIdII" .
)II. /
;II/ 0
awaitLL  
_pagamentoRepositoryLL "
.LL" #
CreateAsyncLL# .
(LL. /
	pagamentoMM 
,MM 
cancellationTokenNN 
)NN 
;NN 
_loggerPP 
.PP 
LogInformationPP 
(PP 
$strQQ g
,QQg h
	pagamentoRR 
.RR 
IdRR 
,RR 
preferenceIdSS 
)SS 
;SS 
returnUU 
newUU (
ProcessCheckoutCommandResultUU /
{VV 	
PagamentoIdWW 
=WW 
	pagamentoWW #
.WW# $
IdWW$ &
,WW& '
PedidoIdXX 
=XX 
	pagamentoXX  
.XX  !
PedidoIdXX! )
,XX) *
QrCodeYY 
=YY 
	pagamentoYY 
.YY 
QrCodeYY %
!YY% &
,YY& '
PreferenceIdZZ 
=ZZ 
	pagamentoZZ $
.ZZ$ %
PreferenceIdZZ% 1
!ZZ1 2
,ZZ2 3
Status[[ 
=[[ 
	pagamento[[ 
.[[ 
Status[[ %
.[[% &
ToString[[& .
([[. /
)[[/ 0
,[[0 1
TotalAmount\\ 
=\\ 
	pagamento\\ #
.\\# $
Amount\\$ *
,\\* +
ProcessedAt]] 
=]] 
	pagamento]] #
.]]# $
	CreatedAt]]$ -
}^^ 	
;^^	 

}__ 
}`` É
rD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Commands\ProcessCheckoutCommand.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Commands  (
{		 
public

 

class

 "
ProcessCheckoutCommand

 '
:

( )
IRequest

* 2
<

2 3(
ProcessCheckoutCommandResult

3 O
>

O P
{ 
public 
Guid 
PedidoId 
{ 
get "
;" #
set$ '
;' (
}) *
public 
decimal 
Amount 
{ 
get  #
;# $
set% (
;( )
}* +
} 
public 

class (
ProcessCheckoutCommandResult -
{ 
public!! 
Guid!! 
PagamentoId!! 
{!!  !
get!!" %
;!!% &
set!!' *
;!!* +
}!!, -
public&& 
Guid&& 
PedidoId&& 
{&& 
get&& "
;&&" #
set&&$ '
;&&' (
}&&) *
public++ 
string++ 
QrCode++ 
{++ 
get++ "
;++" #
set++$ '
;++' (
}++) *
=+++ ,
string++- 3
.++3 4
Empty++4 9
;++9 :
public00 
string00 
PreferenceId00 "
{00# $
get00% (
;00( )
set00* -
;00- .
}00/ 0
=001 2
string003 9
.009 :
Empty00: ?
;00? @
public55 
string55 
Status55 
{55 
get55 "
;55" #
set55$ '
;55' (
}55) *
=55+ ,
string55- 3
.553 4
Empty554 9
;559 :
public:: 
decimal:: 
TotalAmount:: "
{::# $
get::% (
;::( )
set::* -
;::- .
}::/ 0
public?? 
DateTime?? 
ProcessedAt?? #
{??$ %
get??& )
;??) *
set??+ .
;??. /
}??0 1
}@@ 
}AA †
|D:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Commands\ConfirmPagamentoCommandValidator.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Commands  (
{ 
internal		 
class		 ,
 ConfirmPagamentoCommandValidator		 3
{

 
} 
} ×:
zD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Commands\ConfirmPagamentoCommandHandler.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Commands  (
{ 
public 

class *
ConfirmPagamentoCommandHandler /
: 	
IRequestHandler
 
< #
ConfirmPagamentoCommand 1
,1 2)
ConfirmPagamentoCommandResult3 P
>P Q
{ 
private 
readonly  
IPagamentoRepository - 
_pagamentoRepository. B
;B C
private 
readonly 
IPagamentoService *
_pagamentoService+ <
;< =
private 
readonly  
IPedidoServiceClient - 
_pedidoServiceClient. B
;B C
private 
readonly 
ILogger  
<  !*
ConfirmPagamentoCommandHandler! ?
>? @
_loggerA H
;H I
public *
ConfirmPagamentoCommandHandler -
(- . 
IPagamentoRepository  
pagamentoRepository! 4
,4 5
IPagamentoService 
pagamentoService .
,. / 
IPedidoServiceClient  
pedidoServiceClient! 4
,4 5
ILogger 
< *
ConfirmPagamentoCommandHandler 2
>2 3
logger4 :
): ;
{ 	 
_pagamentoRepository  
=! "
pagamentoRepository# 6
;6 7
_pagamentoService 
= 
pagamentoService  0
;0 1 
_pedidoServiceClient  
=! "
pedidoServiceClient# 6
;6 7
_logger 
= 
logger 
; 
}   	
public"" 
async"" 
Task"" 
<"" )
ConfirmPagamentoCommandResult"" 7
>""7 8
Handle""9 ?
(""? @#
ConfirmPagamentoCommand## #
request##$ +
,##+ ,
CancellationToken$$ 
cancellationToken$$ /
)$$/ 0
{%% 	
_logger&& 
.&& 
LogInformation&& "
(&&" #
$str'' >
,''> ?
request(( 
.(( 
PedidoId((  
)((  !
;((! "
var** 
	pagamento** 
=** 
await++  
_pagamentoRepository++ *
.++* +
GetByPedidoIdAsync+++ =
(++= >
request,, 
.,, 
PedidoId,, $
,,,$ %
cancellationToken-- %
)--% &
;--& '
if// 
(// 
	pagamento// 
==// 
null// !
&&//" $
!//% &
string//& ,
.//, -
IsNullOrWhiteSpace//- ?
(//? @
request//@ G
.//G H
PreferenceId//H T
)//T U
)//U V
{00 
	pagamento11 
=11 
await22  
_pagamentoRepository22 .
.22. /"
GetByPreferenceIdAsync22/ E
(22E F
request33 
.33  
PreferenceId33  ,
,33, -
cancellationToken44 )
)44) *
;44* +
}55 
if77 
(77 
	pagamento77 
==77 
null77 !
)77! "
{88 
throw99 
new99 
NotFoundException99 +
(99+ ,
$":: 
$str:: =
{::= >
request::> E
.::E F
PedidoId::F N
}::N O
"::O P
)::P Q
;::Q R
};; 
if>> 
(>> 
	pagamento>> 
.>> 
Status>>  
==>>! #
PagamentoStatus>>$ 3
.>>3 4
Approved>>4 <
)>>< =
{?? 
return@@ 
CriarResultado@@ %
(@@% &
	pagamento@@& /
,@@/ 0
true@@1 5
)@@5 6
;@@6 7
}AA 
varDD 
aprovadoDD 
=DD 
awaitEE 
_pagamentoServiceEE '
.EE' ( 
VerifyPagamentoAsyncEE( <
(EE< =
	pagamentoFF 
.FF 
PreferenceIdFF *
!FF* +
)FF+ ,
;FF, -
ifHH 
(HH 
!HH 
aprovadoHH 
)HH 
{II 
returnJJ 
CriarResultadoJJ %
(JJ% &
	pagamentoJJ& /
,JJ/ 0
falseJJ1 6
)JJ6 7
;JJ7 8
}KK 
varMM 
pagamentoIdMM 
=MM 
requestNN 
.NN 
PagamentoIdNN #
??NN$ &
GuidNN' +
.NN+ ,
NewGuidNN, 3
(NN3 4
)NN4 5
.NN5 6
ToStringNN6 >
(NN> ?
)NN? @
;NN@ A
	pagamentoPP 
.PP 
ConfirmPP 
(PP 
pagamentoIdPP )
)PP) *
;PP* +
awaitRR  
_pagamentoRepositoryRR &
.RR& '
UpdateAsyncRR' 2
(RR2 3
	pagamentoSS 
,SS 
cancellationTokenTT !
)TT! "
;TT" #
tryVV 
{WW 
awaitXX  
_pedidoServiceClientXX *
.XX* +#
UpdatePedidoStatusAsyncXX+ B
(XXB C
	pagamentoYY 
.YY 
PedidoIdYY &
,YY& '
$strZZ 
,ZZ 
cancellationToken[[ %
)[[% &
;[[& '
}\\ 
catch]] 
(]] 
	Exception]] 
ex]] 
)]]  
{^^ 
_logger__ 
.__ 
LogError__  
(__  !
ex`` 
,`` 
$straa C
,aaC D
	pagamentobb 
.bb 
PedidoIdbb &
)bb& '
;bb' (
}cc 
returnee 
CriarResultadoee !
(ee! "
	pagamentoee" +
,ee+ ,
trueee- 1
)ee1 2
;ee2 3
}ff 	
privatehh 
statichh )
ConfirmPagamentoCommandResulthh 4
CriarResultadohh5 C
(hhC D
	Pagamentoii 
.ii 
Domainii 
.ii 
Entitiesii %
.ii% &
	Pagamentoii& /
	pagamentoii0 9
,ii9 :
booljj 

confirmadojj 
)jj 
{kk 	
returnll 
newll )
ConfirmPagamentoCommandResultll 4
{mm 
PagamentoIdnn 
=nn 
	pagamentonn '
.nn' (
Idnn( *
,nn* +
PedidoIdoo 
=oo 
	pagamentooo $
.oo$ %
PedidoIdoo% -
,oo- .
Statuspp 
=pp 
	pagamentopp "
.pp" #
Statuspp# )
.pp) *
ToStringpp* 2
(pp2 3
)pp3 4
,pp4 5
TotalAmountqq 
=qq 
	pagamentoqq '
.qq' (
Amountqq( .
,qq. /
ConfirmedAtrr 
=rr 
	pagamentorr '
.rr' (
PaidAtrr( .
??ss  
	pagamentoss! *
.ss* +
	UpdatedAtss+ 4
??tt  
	pagamentott! *
.tt* +
	CreatedAttt+ 4
,tt4 5
PagamentoConfirmeduu "
=uu# $

confirmadouu% /
}vv 
;vv 
}ww 	
}xx 
}yy Ñ
sD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Application\Commands\ConfirmPagamentoCommand.cs
	namespace 	
	Pagamento
 
. 
Application 
.  
Commands  (
{ 
public 

class #
ConfirmPagamentoCommand (
:) *
IRequest+ 3
<3 4)
ConfirmPagamentoCommandResult4 Q
>Q R
{ 
public

 
Guid

 
PedidoId

 
{

 
get

 "
;

" #
set

$ '
;

' (
}

) *
public 
string 
? 
PreferenceId #
{$ %
get& )
;) *
set+ .
;. /
}0 1
public 
string 
? 
PagamentoId "
{# $
get% (
;( )
set* -
;- .
}/ 0
} 
public 

class )
ConfirmPagamentoCommandResult .
{ 
public 
Guid 
PagamentoId 
{  !
get" %
;% &
set' *
;* +
}, -
public## 
Guid## 
PedidoId## 
{## 
get## "
;##" #
set##$ '
;##' (
}##) *
public(( 
string(( 
Status(( 
{(( 
get(( "
;((" #
set(($ '
;((' (
}(() *
=((+ ,
string((- 3
.((3 4
Empty((4 9
;((9 :
public-- 
decimal-- 
TotalAmount-- "
{--# $
get--% (
;--( )
set--* -
;--- .
}--/ 0
public22 
DateTime22 
ConfirmedAt22 #
{22$ %
get22& )
;22) *
set22+ .
;22. /
}220 1
public77 
bool77 
PagamentoConfirmed77 &
{77' (
get77) ,
;77, -
set77. 1
;771 2
}773 4
}88 
}99 