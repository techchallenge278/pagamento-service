·å
RD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Api\Program.cs
var 
builder 
= 
WebApplication 
. 
CreateBuilder *
(* +
args+ /
)/ 0
;0 1)
ConfigureApplicationEnvironment 
(  
)  !
;! "
builder 
. 
Services 
. 
AddInfrastructure "
(" #
builder# *
.* +
Configuration+ 8
)8 9
;9 :
builder 
. 
Services 
. 
AddApplication 
(  
)  !
;! "!
ConfigureAuthentication 
( 
builder 
)  
;  ! 
ConfigureAuthorization 
( 
builder 
) 
;  
builder 
. 
Services 
. 
AddHealthChecks  
(  !
)! "
;" #
builder 
. 
Services 
. 
AddControllers 
(  
options  '
=>( *
{ 
options   
.   
Filters   
.   
Add   
<   '
ApiExceptionFilterAttribute   3
>  3 4
(  4 5
)  5 6
;  6 7
}!! 
)!! 
;!! 
builder## 
.## 
Services## 
.## 

AddMediatR## 
(## 
cfg## 
=>##  "
cfg$$ 
.$$ (
RegisterServicesFromAssembly$$ $
($$$ %
typeof$$% +
($$+ ,"
ProcessCheckoutCommand$$, B
)$$B C
.$$C D
Assembly$$D L
)$$L M
)%% 
;%% 
builder&& 
.&& 
Services&& 
.&& #
AddEndpointsApiExplorer&& (
(&&( )
)&&) *
;&&* +
builder'' 
.'' 
Services'' 
.'' 
AddSwaggerGen'' 
('' 
c''  
=>''! #
{(( 
c)) 
.)) 

SwaggerDoc)) 
()) 
$str)) 
,)) 
new)) 
	Microsoft)) $
.))$ %
OpenApi))% ,
.)), -
Models))- 3
.))3 4
OpenApiInfo))4 ?
{** 
Title++ 
=++ 
$str++ &
,++& '
Version,, 
=,, 
$str,, 
,,, 
Description-- 
=-- 
$str-- H
}.. 
).. 
;.. 
}// 
)// 
;// 
var22 
app22 
=22 	
builder22
 
.22 
Build22 
(22 
)22 
;22 
var44 

connection44 
=44 
app44 
.44 
Configuration44 "
.44" #
GetConnectionString44# 6
(446 7
$str447 N
)44N O
;44O P
if66 
(66 
!66 
string66 
.66 
IsNullOrWhiteSpace66 
(66 

connection66 )
)66) *
)66* +
{77 
ExecuteMigrations88 
(88 
app88 
)88 
;88 
}99 
ConfigurePipeline== 
(== 
app== 
)== 
;== 
ExecuteMigrations@@ 
(@@ 
app@@ 
)@@ 
;@@ 
awaitBB 
appBB 	
.BB	 

RunAsyncBB
 
(BB 
)BB 
;BB 
staticEE 
voidEE +
ConfigureApplicationEnvironmentEE +
(EE+ ,
)EE, -
{FF 
TimeZoneInfoHH 
brazilTimeZoneHH 
;HH  
tryII 
{JJ 
brazilTimeZoneKK 
=KK 
TimeZoneInfoKK %
.KK% &"
FindSystemTimeZoneByIdKK& <
(KK< =
$strKK= ]
)KK] ^
;KK^ _
}LL 
catchMM 	
{NN 
brazilTimeZoneOO 
=OO 
TimeZoneInfoOO %
.OO% &"
FindSystemTimeZoneByIdOO& <
(OO< =
$strOO= P
)OOP Q
;OOQ R
}PP 
	AppDomainQQ 
.QQ 
CurrentDomainQQ 
.QQ 
SetDataQQ #
(QQ# $
$strQQ$ .
,QQ. /
brazilTimeZoneQQ0 >
)QQ> ?
;QQ? @
varTT 
cultureInfoTT 
=TT 
newTT 
CultureInfoTT %
(TT% &
$strTT& -
)TT- .
;TT. /
CultureInfoUU 
.UU '
DefaultThreadCurrentCultureUU +
=UU, -
cultureInfoUU. 9
;UU9 :
CultureInfoVV 
.VV )
DefaultThreadCurrentUICultureVV -
=VV. /
cultureInfoVV0 ;
;VV; <
}WW 
staticYY 
voidYY #
ConfigureAuthenticationYY #
(YY# $!
WebApplicationBuilderYY$ 9
builderYY: A
)YYA B
{ZZ 
builder[[ 
.[[ 
Services[[ 
.[[ 
AddAuthentication[[ &
([[& '
JwtBearerDefaults[[' 8
.[[8 9 
AuthenticationScheme[[9 M
)[[M N
.\\ 	
AddJwtBearer\\	 
(\\ 
options\\ 
=>\\  
{]] 	
var^^ 
	authority^^ 
=^^ 
builder^^ #
.^^# $
Configuration^^$ 1
[^^1 2
$str^^2 B
]^^B C
;^^C D
var__ 
audience__ 
=__ 
builder__ "
.__" #
Configuration__# 0
[__0 1
$str__1 @
]__@ A
;__A B
if`` 
(`` 
string`` 
.`` 
IsNullOrWhiteSpace`` )
(``) *
	authority``* 3
)``3 4
||``5 7
string``8 >
.``> ?
IsNullOrWhiteSpace``? Q
(``Q R
audience``R Z
)``Z [
)``[ \
{aa 
ConfigureLocalJwtbb !
(bb! "
optionsbb" )
,bb) *
builderbb+ 2
.bb2 3
Configurationbb3 @
)bb@ A
;bbA B
}cc 
elsedd 
{ee  
ConfigureExternalJwtff $
(ff$ %
optionsff% ,
,ff, -
	authorityff. 7
,ff7 8
audienceff9 A
,ffA B
builderffC J
.ffJ K
EnvironmentffK V
)ffV W
;ffW X
}gg 
}hh 	
)hh	 

;hh
 
}ii 
statickk 
voidkk 
ConfigureLocalJwtkk 
(kk 
JwtBearerOptionskk .
optionskk/ 6
,kk6 7
IConfigurationkk8 F
configurationkkG T
)kkT U
{ll 
varnn 
	jwtSecretnn 
=nn 
configurationnn !
[nn! "
$strnn" .
]nn. /
??nn0 2
thrownn3 8
newnn9 <%
InvalidOperationExceptionnn= V
(nnV W
$strnnW s
)nns t
;nnt u
varoo 
	jwtIssueroo 
=oo 
configurationoo !
[oo! "
$stroo" .
]oo. /
??oo0 2
$stroo3 I
;ooI J
varpp 
jwtAudiencepp 
=pp 
configurationpp #
[pp# $
$strpp$ 2
]pp2 3
??pp4 6
$strpp7 I
;ppI J
optionsrr 
.rr %
TokenValidationParametersrr %
=rr& '
newrr( +%
TokenValidationParametersrr, E
{ss 
ValidateIssuertt 
=tt 
truett 
,tt 
ValidateAudienceuu 
=uu 
trueuu 
,uu  
ValidateLifetimevv 
=vv 
truevv 
,vv  $
ValidateIssuerSigningKeyww  
=ww! "
trueww# '
,ww' (
ValidIssuerxx 
=xx 
	jwtIssuerxx 
,xx  
ValidAudienceyy 
=yy 
jwtAudienceyy #
,yy# $
IssuerSigningKeyzz 
=zz 
newzz  
SymmetricSecurityKeyzz 3
(zz3 4
Encodingzz4 <
.zz< =
UTF8zz= A
.zzA B
GetByteszzB J
(zzJ K
	jwtSecretzzK T
)zzT U
)zzU V
,zzV W
	ClockSkew{{ 
={{ 
TimeSpan{{ 
.{{ 
FromMinutes{{ (
({{( )
$num{{) *
){{* +
}|| 
;|| 
}}} 
static 
void  
ConfigureExternalJwt  
(  !
JwtBearerOptions! 1
options2 9
,9 :
string; A
	authorityB K
,K L
stringM S
audienceT \
,\ ]
IWebHostEnvironment^ q
environmentr }
)} ~
{ÄÄ 
options
ÅÅ 
.
ÅÅ 
	Authority
ÅÅ 
=
ÅÅ 
	authority
ÅÅ !
;
ÅÅ! "
options
ÇÇ 
.
ÇÇ 
Audience
ÇÇ 
=
ÇÇ 
audience
ÇÇ 
;
ÇÇ  
if
ÑÑ 
(
ÑÑ 
environment
ÑÑ 
.
ÑÑ 
IsDevelopment
ÑÑ !
(
ÑÑ! "
)
ÑÑ" #
)
ÑÑ# $
{
ÖÖ 
options
ÜÜ 
.
ÜÜ "
RequireHttpsMetadata
ÜÜ $
=
ÜÜ% &
false
ÜÜ' ,
;
ÜÜ, -
}
áá 
options
ââ 
.
ââ '
TokenValidationParameters
ââ %
=
ââ& '
new
ââ( +'
TokenValidationParameters
ââ, E
{
ää 
ValidateIssuer
ãã 
=
ãã 
true
ãã 
,
ãã 
ValidateAudience
åå 
=
åå 
true
åå 
,
åå  
ValidateLifetime
çç 
=
çç 
true
çç 
,
çç  &
ValidateIssuerSigningKey
éé  
=
éé! "
true
éé# '
,
éé' (
	ClockSkew
èè 
=
èè 
TimeSpan
èè 
.
èè 
FromMinutes
èè (
(
èè( )
$num
èè) *
)
èè* +
,
èè+ ,
ValidIssuers
êê 
=
êê 
new
êê 
[
êê 
]
êê 
{
êê 
	authority
êê (
}
êê) *
,
êê* +
ValidAudiences
ëë 
=
ëë 
new
ëë 
[
ëë 
]
ëë 
{
ëë  
audience
ëë! )
}
ëë* +
}
íí 
;
íí 
}ìì 
staticïï 
void
ïï $
ConfigureAuthorization
ïï "
(
ïï" ##
WebApplicationBuilder
ïï# 8
builder
ïï9 @
)
ïï@ A
{ññ 
builder
óó 
.
óó 
Services
óó 
.
óó %
AddAuthorizationBuilder
óó ,
(
óó, -
)
óó- .
.
òò 	
	AddPolicy
òò	 
(
òò 
$str
òò 
,
òò 
policy
òò  &
=>
òò' )
{
ôô 	
policy
öö 
.
öö &
RequireAuthenticatedUser
öö +
(
öö+ ,
)
öö, -
;
öö- .
policy
õõ 
.
õõ 
RequireAssertion
õõ #
(
õõ# $
context
õõ$ +
=>
õõ, .
{
úú 
var
ùù 
roles
ùù 
=
ùù 
context
ùù #
.
ùù# $
User
ùù$ (
.
ùù( )
FindAll
ùù) 0
(
ùù0 1
$str
ùù1 A
)
ùùA B
.
ûû 
Concat
ûû 
(
ûû 
context
ûû #
.
ûû# $
User
ûû$ (
.
ûû( )
FindAll
ûû) 0
(
ûû0 1
$str
ûû1 8
)
ûû8 9
)
ûû9 :
.
üü 
Concat
üü 
(
üü 
context
üü #
.
üü# $
User
üü$ (
.
üü( )
FindAll
üü) 0
(
üü0 1
$str
üü1 7
)
üü7 8
)
üü8 9
.
†† 
Select
†† 
(
†† 
c
†† 
=>
††  
c
††! "
.
††" #
Value
††# (
)
††( )
;
††) *
return
¢¢ 
roles
¢¢ 
.
¢¢ 
Any
¢¢  
(
¢¢  !
role
¢¢! %
=>
¢¢& (
role
¢¢) -
.
¢¢- .
Equals
¢¢. 4
(
¢¢4 5
$str
¢¢5 <
,
¢¢< =
StringComparison
¢¢> N
.
¢¢N O
OrdinalIgnoreCase
¢¢O `
)
¢¢` a
||
¢¢b d
role
££' +
.
££+ ,
Equals
££, 2
(
££2 3
$str
££3 B
,
££B C
StringComparison
££D T
.
££T U
OrdinalIgnoreCase
££U f
)
££f g
)
££g h
;
££h i
}
§§ 
)
§§ 
;
§§ 
}
•• 	
)
••	 

;
••
 
}¶¶ 
static®® 
void
®® 
ConfigurePipeline
®® 
(
®® 
WebApplication
®® ,
app
®®- 0
)
®®0 1
{©© 
if
™™ 
(
™™ 
app
™™ 
.
™™ 
Environment
™™ 
.
™™ 
IsDevelopment
™™ %
(
™™% &
)
™™& '
)
™™' (
{
´´ 
app
¨¨ 
.
¨¨ 

UseSwagger
¨¨ 
(
¨¨ 
)
¨¨ 
;
¨¨ 
app
≠≠ 
.
≠≠ 
UseSwaggerUI
≠≠ 
(
≠≠ 
c
≠≠ 
=>
≠≠ 
{
ÆÆ 	
c
ØØ 
.
ØØ 
SwaggerEndpoint
ØØ 
(
ØØ 
$str
ØØ 8
,
ØØ8 9
$str
ØØ: S
)
ØØS T
;
ØØT U
c
∞∞ 
.
∞∞ 
RoutePrefix
∞∞ 
=
∞∞ 
string
∞∞ "
.
∞∞" #
Empty
∞∞# (
;
∞∞( )
}
±± 	
)
±±	 

;
±±
 
}
≤≤ 
app
¥¥ 
.
¥¥ !
UseHttpsRedirection
¥¥ 
(
¥¥ 
)
¥¥ 
;
¥¥ 
app
µµ 
.
µµ 
UseAuthentication
µµ 
(
µµ 
)
µµ 
;
µµ 
app
∂∂ 
.
∂∂ 
UseAuthorization
∂∂ 
(
∂∂ 
)
∂∂ 
;
∂∂ 
app
∏∏ 
.
∏∏ 
Use
∏∏ 
(
∏∏ 
async
∏∏ 
(
∏∏ 
context
∏∏ 
,
∏∏ 
next
∏∏  
)
∏∏  !
=>
∏∏" $
{
ππ 
if
∫∫ 

(
∫∫ 
string
∫∫ 
.
∫∫ 
IsNullOrEmpty
∫∫  
(
∫∫  !
context
∫∫! (
.
∫∫( )
Request
∫∫) 0
.
∫∫0 1
Path
∫∫1 5
)
∫∫5 6
||
∫∫7 9
context
∫∫: A
.
∫∫A B
Request
∫∫B I
.
∫∫I J
Path
∫∫J N
==
∫∫O Q
$str
∫∫R U
)
∫∫U V
{
ªª 	
context
ºº 
.
ºº 
Response
ºº 
.
ºº 
Redirect
ºº %
(
ºº% &
$str
ºº& ;
)
ºº; <
;
ºº< =
return
ΩΩ 
;
ΩΩ 
}
ææ 	
await
øø 
next
øø 
(
øø 
)
øø 
;
øø 
}
¿¿ 
)
¿¿ 
;
¿¿ 
app
√√ 
.
√√ 
MapHealthChecks
√√ 
(
√√ 
$str
√√ !
)
√√! "
;
√√" #
app
ƒƒ 
.
ƒƒ 
MapControllers
ƒƒ 
(
ƒƒ 
)
ƒƒ 
;
ƒƒ 
}≈≈ 
static«« 
void
«« 
ExecuteMigrations
«« 
(
«« 
WebApplication
«« ,
app
««- 0
)
««0 1
{»» 
if
…… 
(
…… 
app
…… 
.
…… 
Environment
…… 
.
…… 
IsDevelopment
…… %
(
……% &
)
……& '
)
……' (
{
   
using
ÀÀ 
var
ÀÀ 
scope
ÀÀ 
=
ÀÀ 
app
ÀÀ 
.
ÀÀ 
Services
ÀÀ &
.
ÀÀ& '
CreateScope
ÀÀ' 2
(
ÀÀ2 3
)
ÀÀ3 4
;
ÀÀ4 5
var
ÃÃ 
services
ÃÃ 
=
ÃÃ 
scope
ÃÃ 
.
ÃÃ 
ServiceProvider
ÃÃ ,
;
ÃÃ, -
try
ÕÕ 
{
ŒŒ 	
var
œœ 
context
œœ 
=
œœ 
services
œœ "
.
œœ" # 
GetRequiredService
œœ# 5
<
œœ5 6
	Pagamento
œœ6 ?
.
œœ? @
Infrastructure
œœ@ N
.
œœN O
Data
œœO S
.
œœS T 
PagamentoDbContext
œœT f
>
œœf g
(
œœg h
)
œœh i
;
œœi j
context
–– 
.
–– 
Database
–– 
.
–– 
Migrate
–– $
(
––$ %
)
––% &
;
––& '
}
—— 	
catch
““ 
(
““ 
	Exception
““ 
ex
““ 
)
““ 
{
”” 	
var
‘‘ 
logger
‘‘ 
=
‘‘ 
services
‘‘ !
.
‘‘! " 
GetRequiredService
‘‘" 4
<
‘‘4 5
ILogger
‘‘5 <
<
‘‘< =
Program
‘‘= D
>
‘‘D E
>
‘‘E F
(
‘‘F G
)
‘‘G H
;
‘‘H I
logger
’’ 
.
’’ 
LogError
’’ 
(
’’ 
ex
’’ 
,
’’ 
$str
’’  <
)
’’< =
;
’’= >
}
÷÷ 	
}
◊◊ 
}ÿÿ 
return⁄⁄ 
$num
⁄⁄ 
;
⁄⁄ 	
public‹‹ 
partial
‹‹ 
class
‹‹ 
Program
‹‹ 
{›› 
	protected
ﬁﬁ 
Program
ﬁﬁ 
(
ﬁﬁ 
)
ﬁﬁ 
{
ﬁﬁ 
}
ﬁﬁ 
}ﬂﬂ Ö
_D:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Api\Models\ErrorResponse.cs
	namespace 	
	Pagamento
 
. 
Api 
. 
Models 
; 
public 
class 
ErrorResponse 
{ 
public 

ErrorResponse 
( 
) 
{		 
Errors

 
=

 
new

 
List

 
<

 
string

  
>

  !
(

! "
)

" #
;

# $
} 
public 

ErrorResponse 
( 
string 
error  %
)% &
:' (
this) -
(- .
). /
{ 
Errors 
. 
Add 
( 
error 
) 
; 
} 
public 

ErrorResponse 
( 
IEnumerable $
<$ %
string% +
>+ ,
errors- 3
)3 4
:5 6
this7 ;
(; <
)< =
{ 
Errors 
. 
AddRange 
( 
errors 
) 
;  
} 
public 

List 
< 
string 
> 
Errors 
{  
get! $
;$ %
set& )
;) *
}+ ,
public 

string 
? 
TraceId 
{ 
get  
;  !
set" %
;% &
}' (
} — 
nD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Api\Filters\ApiExceptionFilterAttribute.cs
	namespace 	
	Pagamento
 
. 
Api 
. 
Filters 
;  
[ 
AttributeUsage 
( 
AttributeTargets  
.  !
Class! &
|' (
AttributeTargets) 9
.9 :
Method: @
)@ A
]A B
public		 
sealed		 
class		 '
ApiExceptionFilterAttribute		 /
:		0 1$
ExceptionFilterAttribute		2 J
{

 
public 

override 
void 
OnException $
($ %
ExceptionContext% 5
context6 =
)= >
{ 
var 
problemDetails 
=  
CreateProblemDetails 1
(1 2
context2 9
)9 :
;: ;
context 
. 
Result 
= 
new 
ObjectResult )
() *
problemDetails* 8
)8 9
{ 	

StatusCode 
= 
problemDetails '
.' (
Status( .
} 	
;	 

context 
. 
HttpContext 
. 
Response $
.$ %

StatusCode% /
=0 1
problemDetails2 @
.@ A
StatusA G
!G H
.H I
ValueI N
;N O
context 
. 
ExceptionHandled  
=! "
true# '
;' (
} 
private 
static 
ProblemDetails ! 
CreateProblemDetails" 6
(6 7
ExceptionContext7 G
contextH O
)O P
{ 
return 
context 
. 
	Exception  
switch! '
{ 	
NotFoundException 
ex  
=>! #
BuildProblemDetails$ 7
(7 8
StatusCodes 
. 
Status404NotFound -
,- .
ex 
. 
Message 
, 
$str 
)   
,   
ValidationException"" 
ex""  "
=>""# %
BuildProblemDetails""& 9
(""9 :
StatusCodes## 
.## 
Status400BadRequest## /
,##/ 0
ex$$ 
.$$ 
Message$$ 
,$$ 
$str%% #
)&& 
,&& 
DomainException(( 
ex(( 
=>(( !
BuildProblemDetails((" 5
(((5 6
StatusCodes)) 
.)) 
Status400BadRequest)) /
,))/ 0
ex** 
.** 
Message** 
,** 
$str++ 
),, 
,,, 
_.. 
=>.. 
BuildProblemDetails.. $
(..$ %
StatusCodes// 
.// (
Status500InternalServerError// 8
,//8 9
$str00 >
,00> ?
$str11 
,11 
context22 
.22 
	Exception22 !
.22! "
Message22" )
)33 
}44 	
;44	 

}55 
private77 
static77 
ProblemDetails77 !
BuildProblemDetails77" 5
(775 6
int88 
status88 
,88 
string99 
title99 
,99 
string:: 
type:: 
,:: 
string;; 
?;; 
detail;; 
=;; 
null;; 
);; 
{<< 
return== 
new== 
ProblemDetails== !
{>> 	
Status?? 
=?? 
status?? 
,?? 
Title@@ 
=@@ 
title@@ 
,@@ 
TypeAA 
=AA 
typeAA 
,AA 
DetailBB 
=BB 
detailBB 
??BB 
titleBB $
}CC 	
;CC	 

}DD 
}EE Ω3
hD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Api\Controllers\WebhookController.cs
	namespace 	
	Pagamento
 
. 
Api 
. 
Controllers #
{ 
[ 
ApiController 
] 
[ 
Route 

(
 
$str 
) 
] 
[ 
AllowAnonymous 
] 
public 

class 
WebhookController "
:# $
ControllerBase% 3
{ 
private 
readonly 
ILogger  
<  !
WebhookController! 2
>2 3
_logger4 ;
;; <
private 
readonly '
MercadoPagoPagamentoService 4
?4 5
_mercadoPagoService6 I
;I J
public 
WebhookController  
(  !
ILogger 
< 
WebhookController %
>% &
logger' -
,- .
IServiceProvider 
serviceProvider ,
), -
{ 	
_logger 
= 
logger 
; 
try"" 
{## 
_mercadoPagoService$$ #
=$$$ %
serviceProvider$$& 5
.$$5 6

GetService$$6 @
<$$@ A'
MercadoPagoPagamentoService$$A \
>$$\ ]
($$] ^
)$$^ _
;$$_ `
if%% 
(%% 
_mercadoPagoService%% '
==%%( *
null%%+ /
)%%/ 0
{&& 
_logger'' 
.'' 

LogWarning'' &
(''& '
$str''' g
)''g h
;''h i
}(( 
})) 
catch** 
(** 
	Exception** 
ex** 
)**  
{++ 
_logger,, 
.,, 

LogWarning,, "
(,," #
ex,,# %
,,,% &
$str,,' V
,,,V W
ex,,X Z
.,,Z [
Message,,[ b
),,b c
;,,c d
_mercadoPagoService-- #
=--$ %
null--& *
;--* +
}.. 
}// 	
[66 	
HttpPost66	 
(66 
$str66 
)66  
]66  !
[77 	 
ProducesResponseType77	 
(77 
StatusCodes77 )
.77) *
Status200OK77* 5
)775 6
]776 7
public88 
async88 
Task88 
<88 
IActionResult88 '
>88' (
MercadoPagoWebhook88) ;
(88; <
)88< =
{99 	
try:: 
{;; 
if<< 
(<< 
_mercadoPagoService<< '
==<<( *
null<<+ /
)<</ 0
{== 
_logger>> 
.>> 

LogWarning>> &
(>>& '
$str>>' f
)>>f g
;>>g h
return?? 
Ok?? 
(?? 
)?? 
;??  
}@@ 
usingBB 
varBB 
readerBB  
=BB! "
newBB# &
StreamReaderBB' 3
(BB3 4
RequestBB4 ;
.BB; <
BodyBB< @
,BB@ A
EncodingBBB J
.BBJ K
UTF8BBK O
)BBO P
;BBP Q
varCC 
requestBodyCC 
=CC  !
awaitCC" '
readerCC( .
.CC. /
ReadToEndAsyncCC/ =
(CC= >
)CC> ?
;CC? @
_loggerEE 
.EE 
LogInformationEE &
(EE& '
$strEE' X
,EEX Y
requestBodyEEZ e
)EEe f
;EEf g
ifGG 
(GG 
stringGG 
.GG 
IsNullOrEmptyGG (
(GG( )
requestBodyGG) 4
)GG4 5
)GG5 6
{HH 
_loggerII 
.II 

LogWarningII &
(II& '
$strII' I
)III J
;IIJ K
returnJJ 
OkJJ 
(JJ 
)JJ 
;JJ  
}KK 
varNN 
	isSuccessNN 
=NN 
_mercadoPagoServiceNN  3
.NN3 4
ProcessWebhookNN4 B
(NNB C
requestBodyNNC N
,NNN O
outNNP S
varNNT W
transactionIdNNX e
,NNe f
outNNg j
varNNk n
messageNNo v
)NNv w
;NNw x
ifPP 
(PP 
	isSuccessPP 
&&PP  
!PP! "
stringPP" (
.PP( )
IsNullOrEmptyPP) 6
(PP6 7
transactionIdPP7 D
)PPD E
)PPE F
{QQ 
_loggerRR 
.RR 
LogInformationRR *
(RR* +
$strRR+ l
,RRl m
transactionIdRRn {
)RR{ |
;RR| }
_loggerWW 
.WW 
LogInformationWW *
(WW* +
$strWW+ n
,WWn o
transactionIdWWp }
)WW} ~
;WW~ 
}XX 
elseYY 
{ZZ 
_logger[[ 
.[[ 

LogWarning[[ &
([[& '
$str[[' N
,[[N O
message[[P W
)[[W X
;[[X Y
}\\ 
return__ 
Ok__ 
(__ 
)__ 
;__ 
}`` 
catchaa 
(aa 
	Exceptionaa 
exaa 
)aa  
{bb 
_loggercc 
.cc 
LogErrorcc  
(cc  !
excc! #
,cc# $
$strcc% P
)ccP Q
;ccQ R
returnff 
Okff 
(ff 
)ff 
;ff 
}gg 
}hh 	
[oo 	
HttpGetoo	 
(oo 
$stroo 
)oo 
]oo 
[pp 	 
ProducesResponseTypepp	 
(pp 
typeofpp $
(pp$ %
objectpp% +
)pp+ ,
,pp, -
StatusCodespp. 9
.pp9 :
Status200OKpp: E
)ppE F
]ppF G
publicqq 
IActionResultqq 
Testqq !
(qq! "
)qq" #
{rr 	
returnss 
Okss 
(ss 
newss 
{tt 
Messageuu 
=uu 
$struu 7
,uu7 8
	Timestampvv 
=vv 
DateTimevv $
.vv$ %
UtcNowvv% +
,vv+ ,!
MercadoPagoConfiguredww %
=ww& '
_mercadoPagoServiceww( ;
!=ww< >
nullww? C
}xx 
)xx 
;xx 
}yy 	
}zz 
}{{ ˙}
jD:\Projetos\techChallenge - Fase 4\MicroServico-Pagamento\Pagamento.Api\Controllers\PagamentoController.cs
	namespace 	
	Pagamento
 
. 
Api 
. 
Controllers #
;# $
[ 
ApiController 
] 
[ 
Route 
( 
$str 
) 
] 
[ 
	Authorize 

]
 
public 
class 
PagamentoController  
:! "
ControllerBase# 1
{ 
private 
readonly 
	IMediator 
	_mediator (
;( )
private 
readonly 
ILogger 
< 
PagamentoController 0
>0 1
_logger2 9
;9 :
public!! 

PagamentoController!! 
(!! 
	IMediator!! (
mediator!!) 1
,!!1 2
ILogger!!3 :
<!!: ;
PagamentoController!!; N
>!!N O
logger!!P V
)!!V W
{"" 
	_mediator## 
=## 
mediator## 
;## 
_logger$$ 
=$$ 
logger$$ 
;$$ 
}%% 
[// 
AllowAnonymous// 
]// 
[00 
HttpPost00 
(00 
$str00 (
)00( )
]00) *
[11  
ProducesResponseType11 
(11 
typeof11  
(11  !(
ProcessCheckoutCommandResult11! =
)11= >
,11> ?
StatusCodes11@ K
.11K L
Status201Created11L \
)11\ ]
]11] ^
[22  
ProducesResponseType22 
(22 
typeof22  
(22  !
ErrorResponse22! .
)22. /
,22/ 0
StatusCodes221 <
.22< =
Status400BadRequest22= P
)22P Q
]22Q R
[33  
ProducesResponseType33 
(33 
typeof33  
(33  !
ErrorResponse33! .
)33. /
,33/ 0
StatusCodes331 <
.33< =
Status404NotFound33= N
)33N O
]33O P
public44 

async44 
Task44 
<44 
IActionResult44 #
>44# $
ProcessCheckout44% 4
(444 5
[55 	
	FromRoute55	 
]55 
Guid55 
pedidoId55 !
,55! "
[66 	
	FromQuery66	 
]66 
decimal66 
amount66 "
)66" #
{77 
_logger88 
.88 
LogInformation88 
(88 
$str88 _
,88_ `
pedidoId88a i
,88i j
amount88k q
)88q r
;88r s
try:: 
{;; 	
if<< 
(<< 
amount<< 
<=<< 
$num<< 
)<< 
{== 
return>> 

BadRequest>> !
(>>! "
new>>" %
ErrorResponse>>& 3
{>>4 5
Errors>>6 <
=>>= >
new>>? B
List>>C G
<>>G H
string>>H N
>>>N O
{>>P Q
$str>>R }
}>>~ 
}
>>Ä Å
)
>>Å Ç
;
>>Ç É
}?? 
varAA 
commandAA 
=AA 
newAA "
ProcessCheckoutCommandAA 4
{BB 
PedidoIdCC 
=CC 
pedidoIdCC #
,CC# $
AmountDD 
=DD 
amountDD 
}EE 
;EE 
varGG 
resultGG 
=GG 
awaitGG 
	_mediatorGG (
.GG( )
SendGG) -
(GG- .
commandGG. 5
)GG5 6
;GG6 7
_loggerII 
.II 
LogInformationII "
(II" #
$strII# v
,IIv w
resultJJ 
.JJ 
PagamentoIdJJ "
,JJ" #
resultJJ$ *
.JJ* +
PedidoIdJJ+ 3
)JJ3 4
;JJ4 5
returnLL 
CreatedAtActionLL "
(LL" #
nameofMM 
(MM 
GetPagamentoStatusMM )
)MM) *
,MM* +
newNN 
{NN 
pedidoIdNN 
=NN  
resultNN! '
.NN' (
PedidoIdNN( 0
}NN1 2
,NN2 3
resultOO 
)OO 
;OO 
}PP 	
catchQQ 
(QQ 
NotFoundExceptionQQ  
exQQ! #
)QQ# $
{RR 	
_loggerSS 
.SS 

LogWarningSS 
(SS 
exSS !
,SS! "
$strSS# F
,SSF G
pedidoIdSSH P
)SSP Q
;SSQ R
returnTT 
NotFoundTT 
(TT 
newTT 
ErrorResponseTT  -
{TT. /
ErrorsTT0 6
=TT7 8
newTT9 <
ListTT= A
<TTA B
stringTTB H
>TTH I
{TTJ K
exTTL N
.TTN O
MessageTTO V
}TTW X
}TTY Z
)TTZ [
;TT[ \
}UU 	
catchVV 
(VV 
	PagamentoVV 
.VV 
ApplicationVV $
.VV$ %
CommonVV% +
.VV+ ,

ExceptionsVV, 6
.VV6 7
ValidationExceptionVV7 J
exVVK M
)VVM N
{WW 	
_loggerXX 
.XX 

LogWarningXX 
(XX 
exXX !
,XX! "
$strXX# M
,XXM N
exXXO Q
.XXQ R
MessageXXR Y
)XXY Z
;XXZ [
returnYY 

BadRequestYY 
(YY 
newYY !
ErrorResponseYY" /
{YY0 1
ErrorsYY2 8
=YY9 :
newYY; >
ListYY? C
<YYC D
stringYYD J
>YYJ K
{YYL M
exYYN P
.YYP Q
MessageYYQ X
}YYY Z
}YY[ \
)YY\ ]
;YY] ^
}ZZ 	
catch[[ 
([[ 
	Exception[[ 
ex[[ 
)[[ 
{\\ 	
_logger]] 
.]] 
LogError]] 
(]] 
ex]] 
,]]  
$str]]! T
,]]T U
pedidoId]]V ^
)]]^ _
;]]_ `
return^^ 

StatusCode^^ 
(^^ 
$num^^ !
,^^! "
new^^# &
ErrorResponse^^' 4
{^^5 6
Errors^^7 =
=^^> ?
new^^@ C
List^^D H
<^^H I
string^^I O
>^^O P
{^^Q R
$str^^S o
}^^p q
}^^r s
)^^s t
;^^t u
}__ 	
}`` 
[jj 
AllowAnonymousjj 
]jj 
[kk 
HttpPostkk 
(kk 
$strkk '
)kk' (
]kk( )
[ll  
ProducesResponseTypell 
(ll 
typeofll  
(ll  !)
ConfirmPagamentoCommandResultll! >
)ll> ?
,ll? @
StatusCodesllA L
.llL M
Status200OKllM X
)llX Y
]llY Z
[mm  
ProducesResponseTypemm 
(mm 
typeofmm  
(mm  !
ErrorResponsemm! .
)mm. /
,mm/ 0
StatusCodesmm1 <
.mm< =
Status400BadRequestmm= P
)mmP Q
]mmQ R
[nn  
ProducesResponseTypenn 
(nn 
typeofnn  
(nn  !
ErrorResponsenn! .
)nn. /
,nn/ 0
StatusCodesnn1 <
.nn< =
Status404NotFoundnn= N
)nnN O
]nnO P
publicoo 

asyncoo 
Taskoo 
<oo 
IActionResultoo #
>oo# $
ConfirmPagamentooo% 5
(oo5 6
[pp 	
	FromRoutepp	 
]pp 
Guidpp 
pedidoIdpp !
,pp! "
[qq 	
	FromQueryqq	 
]qq 
stringqq 
?qq 
preferenceIdqq (
=qq) *
nullqq+ /
,qq/ 0
[rr 	
	FromQueryrr	 
]rr 
stringrr 
?rr 
pagamentoIdrr '
=rr( )
nullrr* .
)rr. /
{ss 
_loggertt 
.tt 
LogInformationtt 
(tt 
$strtt M
,ttM N
pedidoIdttO W
)ttW X
;ttX Y
tryvv 
{ww 	
varxx 
commandxx 
=xx 
newxx #
ConfirmPagamentoCommandxx 5
{yy 
PedidoIdzz 
=zz 
pedidoIdzz #
,zz# $
PreferenceId{{ 
={{ 
preferenceId{{ +
,{{+ ,
PagamentoId|| 
=|| 
pagamentoId|| )
}}} 
;}} 
var 
result 
= 
await 
	_mediator (
.( )
Send) -
(- .
command. 5
)5 6
;6 7
if
ÅÅ 
(
ÅÅ 
result
ÅÅ 
.
ÅÅ  
PagamentoConfirmed
ÅÅ )
)
ÅÅ) *
{
ÇÇ 
_logger
ÉÉ 
.
ÉÉ 
LogInformation
ÉÉ &
(
ÉÉ& '
$str
ÉÉ' {
,
ÉÉ{ |
result
ÑÑ 
.
ÑÑ 
PagamentoId
ÑÑ &
,
ÑÑ& '
result
ÑÑ( .
.
ÑÑ. /
PedidoId
ÑÑ/ 7
)
ÑÑ7 8
;
ÑÑ8 9
}
ÖÖ 
else
ÜÜ 
{
áá 
_logger
àà 
.
àà 

LogWarning
àà "
(
àà" #
$str
àà# s
,
ààs t
result
ââ 
.
ââ 
PagamentoId
ââ &
,
ââ& '
result
ââ( .
.
ââ. /
PedidoId
ââ/ 7
)
ââ7 8
;
ââ8 9
}
ää 
return
åå 
Ok
åå 
(
åå 
result
åå 
)
åå 
;
åå 
}
çç 	
catch
éé 
(
éé 
NotFoundException
éé  
ex
éé! #
)
éé# $
{
èè 	
_logger
êê 
.
êê 

LogWarning
êê 
(
êê 
ex
êê !
,
êê! "
$str
êê# U
,
êêU V
pedidoId
êêW _
)
êê_ `
;
êê` a
return
ëë 
NotFound
ëë 
(
ëë 
new
ëë 
ErrorResponse
ëë  -
{
ëë. /
Errors
ëë0 6
=
ëë7 8
new
ëë9 <
List
ëë= A
<
ëëA B
string
ëëB H
>
ëëH I
{
ëëJ K
ex
ëëL N
.
ëëN O
Message
ëëO V
}
ëëW X
}
ëëY Z
)
ëëZ [
;
ëë[ \
}
íí 	
catch
ìì 
(
ìì 
	Pagamento
ìì 
.
ìì 
Application
ìì $
.
ìì$ %
Common
ìì% +
.
ìì+ ,

Exceptions
ìì, 6
.
ìì6 7!
ValidationException
ìì7 J
ex
ììK M
)
ììM N
{
îî 	
_logger
ïï 
.
ïï 

LogWarning
ïï 
(
ïï 
ex
ïï !
,
ïï! "
$str
ïï# P
,
ïïP Q
ex
ïïR T
.
ïïT U
Message
ïïU \
)
ïï\ ]
;
ïï] ^
return
ññ 

BadRequest
ññ 
(
ññ 
new
ññ !
ErrorResponse
ññ" /
{
ññ0 1
Errors
ññ2 8
=
ññ9 :
new
ññ; >
List
ññ? C
<
ññC D
string
ññD J
>
ññJ K
{
ññL M
ex
ññN P
.
ññP Q
Message
ññQ X
}
ññY Z
}
ññ[ \
)
ññ\ ]
;
ññ] ^
}
óó 	
catch
òò 
(
òò 
	Exception
òò 
ex
òò 
)
òò 
{
ôô 	
_logger
öö 
.
öö 
LogError
öö 
(
öö 
ex
öö 
,
öö  
$str
öö! U
,
ööU V
pedidoId
ööW _
)
öö_ `
;
öö` a
return
õõ 

StatusCode
õõ 
(
õõ 
$num
õõ !
,
õõ! "
new
õõ# &
ErrorResponse
õõ' 4
{
õõ5 6
Errors
õõ7 =
=
õõ> ?
new
õõ@ C
List
õõD H
<
õõH I
string
õõI O
>
õõO P
{
õõQ R
$str
õõS p
}
õõq r
}
õõs t
)
õõt u
;
õõu v
}
úú 	
}
ùù 
[
§§ 
AllowAnonymous
§§ 
]
§§ 
[
•• 
HttpGet
•• 
(
•• 
$str
•• %
)
••% &
]
••& '
[
¶¶ "
ProducesResponseType
¶¶ 
(
¶¶ 
typeof
¶¶  
(
¶¶  !+
GetPagamentoStatusQueryResult
¶¶! >
)
¶¶> ?
,
¶¶? @
StatusCodes
¶¶A L
.
¶¶L M
Status200OK
¶¶M X
)
¶¶X Y
]
¶¶Y Z
[
ßß "
ProducesResponseType
ßß 
(
ßß 
typeof
ßß  
(
ßß  !
ErrorResponse
ßß! .
)
ßß. /
,
ßß/ 0
StatusCodes
ßß1 <
.
ßß< =
Status404NotFound
ßß= N
)
ßßN O
]
ßßO P
public
®® 

async
®® 
Task
®® 
<
®® 
IActionResult
®® #
>
®®# $ 
GetPagamentoStatus
®®% 7
(
®®7 8
[
®®8 9
	FromRoute
®®9 B
]
®®B C
Guid
®®D H
pedidoId
®®I Q
)
®®Q R
{
©© 
_logger
™™ 
.
™™ 
LogInformation
™™ 
(
™™ 
$str
™™ T
,
™™T U
pedidoId
™™V ^
)
™™^ _
;
™™_ `
try
¨¨ 
{
≠≠ 	
var
ÆÆ 
query
ÆÆ 
=
ÆÆ 
new
ÆÆ %
GetPagamentoStatusQuery
ÆÆ 3
{
ÆÆ4 5
PedidoId
ÆÆ6 >
=
ÆÆ? @
pedidoId
ÆÆA I
}
ÆÆJ K
;
ÆÆK L
var
ØØ 
result
ØØ 
=
ØØ 
await
ØØ 
	_mediator
ØØ (
.
ØØ( )
Send
ØØ) -
(
ØØ- .
query
ØØ. 3
)
ØØ3 4
;
ØØ4 5
if
±± 
(
±± 
!
±± 
result
±± 
.
±± 
Success
±± 
)
±±  
{
≤≤ 
_logger
≥≥ 
.
≥≥ 

LogWarning
≥≥ "
(
≥≥" #
$str
≥≥# T
,
≥≥T U
pedidoId
≥≥V ^
)
≥≥^ _
;
≥≥_ `
return
¥¥ 
NotFound
¥¥ 
(
¥¥  
new
¥¥  #
ErrorResponse
¥¥$ 1
{
¥¥2 3
Errors
¥¥4 :
=
¥¥; <
new
¥¥= @
List
¥¥A E
<
¥¥E F
string
¥¥F L
>
¥¥L M
{
¥¥N O
result
¥¥P V
.
¥¥V W
Error
¥¥W \
??
¥¥] _
$str
¥¥` z
}
¥¥{ |
}
¥¥} ~
)
¥¥~ 
;¥¥ Ä
}
µµ 
_logger
∑∑ 
.
∑∑ 
LogInformation
∑∑ "
(
∑∑" #
$str
∑∑# o
,
∑∑o p
result
∏∏ 
.
∏∏ 
PagamentoId
∏∏ "
,
∏∏" #
result
∏∏$ *
.
∏∏* +
Status
∏∏+ 1
)
∏∏1 2
;
∏∏2 3
return
∫∫ 
Ok
∫∫ 
(
∫∫ 
result
∫∫ 
)
∫∫ 
;
∫∫ 
}
ªª 	
catch
ºº 
(
ºº 
	Exception
ºº 
ex
ºº 
)
ºº 
{
ΩΩ 	
_logger
ææ 
.
ææ 
LogError
ææ 
(
ææ 
ex
ææ 
,
ææ  
$str
ææ! \
,
ææ\ ]
pedidoId
ææ^ f
)
ææf g
;
ææg h
return
øø 

StatusCode
øø 
(
øø 
$num
øø !
,
øø! "
new
øø# &
ErrorResponse
øø' 4
{
øø5 6
Errors
øø7 =
=
øø> ?
new
øø@ C
List
øøD H
<
øøH I
string
øøI O
>
øøO P
{
øøQ R
$str
øøS w
}
øøx y
}
øøz {
)
øø{ |
;
øø| }
}
¿¿ 	
}
¡¡ 
}¬¬ 