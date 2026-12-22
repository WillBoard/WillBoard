# Code style

## C#

### Naming

| Case | Use | Avoid |
|---|---|---|
| Collection | `postCollection`, `postArray`, `postList`, `postDictionary`, `bufferByteSpan` | `posts`, `buffer`, `bufferSpan`, `guidBytes` |
| Object | `cookieOptions`, `jsonSerializerOptions`, `boardIpAddress` | `cookieOptionCollection`, `cookieOption`, `boardIPAddress` |
| Word | `minimum`, `maximum`, `information`, `source`, `number` | `min`, `max`, `info`, `src`, `num` |
| Acronym | `IpVersion`, `GetMd5`, `boardId` | `IPVersion`, `GetMD5`, `boardID` |
| Lambda parameter | `p`, `pm`, `a`, `cipv4b`, `options` | `e`, `x`, `cipv4bc`, `authorization` in a selector |
| Loop | `ti`, `ri` in `for`, `thread` in `foreach` | `j`, `threadIndex` in `for`, `t` in `foreach` |
| External name | `UInt128`, `SKImageInfo`, `FFmpeg`, `new Guid(a, b, c, …)` | `Uint128`, `SkImageInformation`, `Ffmpeg` |

#### Examples

Collection: a name of a variable that holds a collection ends with `Collection` or with the name of its container type (`Array`, `List`, `Dictionary`, `Queue`, `Span`, …). The word before the container names the element (`postArray` holds posts). When the element is a simple type such as `byte` or `char`, the name is the role, then the element type, then the container (`hashByteArray`, `ipAddressByteSpan`). A name of a variable that does not hold a collection may contain a plural word, such as a quantity in units (`minutes`, `seconds`) or the name of an action or a feature (`PermissionIpDeletePosts`).

```csharp
var postCollection = await _postCache.GetCollectionAsync(board);
var postDictionary = new Dictionary<Post, Post[]>();
Span<byte> bufferByteSpan = stackalloc byte[128];
```

Object: a variable holding one object may be named after its role (`result`, `query`) or after its type. A name built from the type keeps the words of the type, also shortened ones, and writes acronyms by the Acronym rule: `cookieOptions` from `CookieOptions`, `boardTimeZoneInfo` from `TimeZoneInfo`, `boardIpAddress` from `IPAddress`.

```csharp
var cookieOptions = new CookieOptions();
var memoryCacheEntryOptions = new MemoryCacheEntryOptions();
```

Word: every word in a name is written in full, without shortening. Lambda parameters and loop counters follow their own rules below.

```csharp
var threadReplyPreviewMaximum = board.ThreadReplyPreviewMaximum;
```

Acronym: an acronym is made of the first letters of words. `Id` (identifier) is treated the same way. Any acronym is allowed. It is written like an ordinary word: the first letter uppercase and the rest lowercase, or all lowercase at the start of a camelCase name.

```csharp
public IpVersion? IpVersion { get; set; }
```

Lambda parameter: a parameter that holds an object of a model type, such as an element of a collection or the argument of a selector, is named with the lowercase acronym of its type (`Post` → `p`, `PostMention` → `pm`, `Authorization` → `a`). An acronym inside the name keeps all its letters (`CountryIpLock` → `cipl`). For simple types such as `string`, `int` or `UInt128` the acronym comes from the name of the element, that is the name of the collection without `Collection` or the container type, digits included (`CountryIpVersion4BlockCollection` → `cipv4b`). It is short and does not conflict with variables in scope, such as `post`.

```csharp
var pinnedPostCollection = postCollection.Where(p => p.Pin == true);
var activePostMentionCollection = postMentionCollection.Where(pm => pm.Active == true);
var isBlocked = board.CountryIpVersion4BlockCollection.Any(cipv4b => cipv4b == post.Country);
var isPermitted = _accountManager.CheckPermission(request.BoardId, a => a.PermissionThreadCopy);
```

A parameter of a callback, a handler or a configuration is named like an ordinary parameter.

```csharp
serviceCollection.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Transient;
});
```

Loop: the counter of a `for` is the lowercase acronym of what it counts (`threadIndex` → `ti`, `replyIndex` → `ri`). `i` is used only when what the loop counts has no name.

```csharp
for (var ti = 0; ti < threadArray.Length; ti++)
{
    for (var ri = 0; ri < threadArray[ti].ReplyArray.Length; ri++)
    {
        Render(threadArray[ti].ReplyArray[ri]);
    }
}
```

The variable of a `foreach` is named like an ordinary variable, after the collection without `Collection` or the container type (`boardCollection` → `board`).

```csharp
foreach (var board in boardCollection)
{
    Render(board);
}
```

External name: names that come from libraries, products or library signatures keep their original spelling, even when they do not follow the rules above: types (`UInt128`, `IPAddress`, `TimeZoneInfo`, `SKImageInfo`), products (`FFmpeg`, `FFprobe`) and parameter names that mirror a library signature (`a`, `b`, `c` passed to `new Guid(a, b, c, …)`). Own names built from them follow the Object rule (`ipAddress`, `boardIpAddress`, `outputSkImageInfo`).

```csharp
var boardTimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(board.TimeZone);
```

### Comparisons

| Case | Use | Avoid |
|---|---|---|
| Null check | `x is null`, `x is not null` | `x == null`, `x != null`, `x.HasValue` |
| Type check | `var typedValue = value as Type;` then `if (typedValue is null)`, `x is Type` | `x is Type name`, `x is not Type name` |
| Boolean (variable, property, method call) | `x == true`, `x == false` | `if (x)`, `!x`, `x is true`, `x is false` |
| Boolean as a value (selector, sort key) | `a => a.PermissionThreadCopy`, `OrderByDescending(p => p.Pin)` | `a => a.PermissionThreadCopy == true` |
| Enum and other values | `x == Enum.Value`, `x != Enum.Value` | `x is Enum.Value`, `x is not Enum.Value` |
| Awaited result | `var isValidated = await ...;` then `if (isValidated == false)` | `if (await ...)` |

When the operand is typed as `object`, convert it with `as` first (for example `var booleanValue = value as bool?;`) and then compare with `== true` / `== false`.

#### Examples

Null check:

```csharp
if (board is null)
{
    return BoardAccess.NotFound;
}
```

Type check:

```csharp
var errorException = exception as ErrorException;
if (errorException is null)
{
    return null;
}

return errorException.Error;
```

Boolean (variable, property, method call):

```csharp
if (string.IsNullOrEmpty(name) == true)
{
    name = board.Anonymous;
}
```

Boolean as a value (selector, sort key): a lambda that passes a boolean on as a value, not as a condition, returns it as is.

```csharp
var threadCollection = postCollection.Where(p => p.ThreadId is null).OrderByDescending(p => p.Pin).ThenByDescending(p => p.Bump);
```

Enum and other values:

```csharp
if (board.Accessibility == BoardAccessibility.Password)
{
    return BoardAccess.PasswordRequired;
}
```

Awaited result:

```csharp
var isValidated = await CsrfService.ValidateAsync(httpContext);
if (isValidated == false)
{
    return Results.BadRequest();
}
```

### Conditionals

| Case | Use | Avoid |
|---|---|---|
| Guard (early exit) | `if` with braces and early `return` | `return condition ? value : null;` |
| Choosing one of two values | `condition ? a : b` | `if` / `else` assigning a variable declared without a value |
| Body | `if` with braces, body on its own lines | `if (x) { y; }`, `if (x) y;` |

#### Examples

Guard (early exit): a `return` where one of the values is `null` or an error result is written as a guard, not as `return condition ? a : b;`. A `condition ? a : null` that assigns a value or passes an argument is a choice of one of two values.

```csharp
public static string Get(HttpContext httpContext)
{
    if (httpContext.Items.TryGetValue(ItemKey, out var csrf) == false)
    {
        return null;
    }

    return csrf as string;
}
```

Choosing one of two values:

```csharp
var format = omitLeadingZeros == true ? "X" : "X4";
FileSpoiler = post.File == true ? post.FileSpoiler : null;
```

Body:

```csharp
if (value < 0)
{
    return string.Format("-{0}", FormatDataSize(-value));
}
```

## JavaScript

### Naming

| Case | Use | Avoid |
|---|---|---|
| Collection | `replySectionElementCollection`, `threadCollection`, `sizeSuffixArray` | `replySectionElements`, `replies` |
| Word | `previewMaximum`, `informationDivElement`, `magnitude` | `previewMax`, `infoDivElement`, `mag` |
| Acronym | `ipNumber`, `fileDivElement`, `boardId` | `IPNumber`, `fileDIVElement`, `boardID` |
| Element | `postFormElement`, `informationDivElement`, `replyAnchorElement` | `postForm`, `form`, `replyHyperlinkElement` |
| Constant | `boardViewType.classicBoard`, `watcherConfigurationKey` | `BoardViewType.ClassicBoard`, `WatcherConfigurationKey` |
| Lambda parameter | `w`, `ipn`, `event` | `x`, `ipnc` |
| Loop | `for (let fieldElement of fieldElementCollection)`, `ri` in `for` | `fei` in `for` over a whole collection, `replyIndex` |
| External name | `innerHTML`, `XMLHttpRequest` | `innerHtml`, `XmlHttpRequest` |

#### Examples

Collection: a name of a variable that holds a collection ends with `Collection` or with the name of its container type (`Array`, `NodeList`). A name of a variable that does not hold a collection may contain a plural word, such as a quantity in units (`minutes`, `seconds`) or the name of an action or a feature (`informationLastRepliesAnchorElement`).

```js
let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
```

Word: every word in a name is written in full, without shortening. Lambda parameters and loop counters follow their own rules below.

```js
let previewMaximum = boardConfiguration.threadReplyPreviewMaximum;
```

Acronym: an acronym is made of the first letters of words. `Id` (identifier) and HTML tag names (`Div`, `Img`, `Li`) are treated the same way. Any acronym is allowed. It is written like an ordinary word: the first letter uppercase and the rest lowercase, or all lowercase at the start of a camelCase name.

```js
let ipNumber = post.ipNumber;
```

Element: a name of a variable that holds a DOM element ends with `Element`, usually preceded by the tag name. A single-letter tag is written as the full name of the element (`a` → `Anchor`, `p` → `Paragraph`).

```js
let postFormElement = document.querySelector('section.post form');
```

Constant: a value declared with `const` and the keys of an object used as an enum are written in camelCase, like any other name.

```js
const boardViewType = {
    none: 0,
    classicBoard: 1,
    classicThread: 2
};
```

Lambda parameter: a parameter that holds an element of a collection is named with the lowercase acronym of the element (`thread` → `t`). For simple values such as strings or numbers the acronym comes from the name of the element, that is the name of the collection without `Collection` or the container type (`ipNumberCollection` → `ipn`). An acronym inside the name keeps all its letters. It is short and does not conflict with variables in scope.

```js
let threadIndex = watcherConfiguration.threadCollection.findIndex(t => t.boardId === boardId && t.threadId === threadId);
```

A parameter of any other function, such as a callback or an event listener, is named like an ordinary parameter.

```js
window.addEventListener('after-create-thread-article-element-event', function (event) {
    addWatcherOptionAnchorElement(event.detail.element);
}, false);
```

Loop: a loop that only reads the elements of a collection is a `for...of`. The element is named after the collection without `Collection` or the container type (`fieldElementCollection` → `fieldElement`). When that name is already taken in scope, a word for the role is added (`currentReplySectionElement`).

```js
for (let fieldElement of fieldElementCollection) {
    let optionElementCollection = fieldElement.querySelectorAll('input[type=checkbox]');
    for (let optionElement of optionElementCollection) {
        optionElement.checked = false;
    }
}
```

A `for` with an index is used only when the loop covers a part of a collection, with the end of that part as its bound, or when the index is needed for something other than reading the element. The counter is the lowercase acronym of what it counts (`replyIndex` → `ri`). `i` is used only when what the loop counts has no name.

```js
let replySectionElementCollection = threadArticleElement.querySelectorAll('section.reply');
for (let ri = 0; ri < replySectionElementCollection.length - replyPreviewMaximum; ri++) {
    replySectionElementCollection[ri].remove();
}
```

External name: names that come from the browser API or libraries keep their original spelling (`innerHTML`, `XMLHttpRequest`, `NodeList`). Own names built from them follow the rules.

```js
let xmlHttpRequest = new XMLHttpRequest();
```

### Declarations

| Case | Use | Avoid |
|---|---|---|
| Variable | `let` | `var`, `const` |
| Top-level value that is never reassigned | `const` | `let`, `var` |

#### Examples

Variable:

```js
let minutes = Math.floor(secondsNumber / 60);
```

Top-level value that is never reassigned: a value declared outside any function or class is `const` when nothing assigns it again. A value loaded later, such as a configuration read from `localStorage`, stays `let`.

```js
const watcherConfigurationKey = 'watcher';

let watcherConfiguration = {
    threadCollection: []
};
```

### Strings

| Case | Use | Avoid |
|---|---|---|
| Text | `'section.post'` | `"section.post"` |
| Text with values | `` `${minutes}:${seconds}` `` | `minutes + ':' + seconds` |

#### Examples

Text:

```js
let postElement = document.querySelector('section.post');
```

Text with values:

```js
let progress = `${((event.loaded / event.total) * 100).toFixed(0)}%`;
```

### Comparisons

| Case | Use | Avoid |
|---|---|---|
| Null check | `x == null`, `x != null` | `if (x)`, `x === null`, `x !== null`, `x === undefined` |
| Boolean | `x === true`, `x === false` | `if (x)`, `!x`, `x == true`, `x !== true`, `x !== false` |
| Other values | `x === y`, `x !== y` | `x == y`, `x != y`, `(x === y) === false` |
| Contains | `xArray.includes(x) === true` | `xArray.indexOf(x) > -1` |
| Awaited result | `let isValidated = await ...;` then `if (isValidated === false)` | `if (await ...)` |

#### Examples

Null check: `== null` also matches `undefined`, which is why it is the one place where `==` is used.

```js
let postElement = document.querySelector('section.post');
if (postElement == null) {
    return;
}
```

Boolean:

```js
if (postElement.classList.contains('hide') === true) {
    postElement.classList.remove('hide');
}
```

Other values:

```js
let postId = parseInt(postElement.getAttribute('data-postid'));
if (postId === post.postId) {
    postElement.classList.add('highlight');
}
```

Contains:

```js
if (imageMimeTypeArray.includes(mime) === true) {
    let imgElement = document.createElement('img');
    imgElement.setAttribute('src', source);
    figureElement.appendChild(imgElement);
}
```

Awaited result:

```js
let isVerified = await verifyAsync(formElement);
if (isVerified === false) {
    return;
}
```

### Conditionals

| Case | Use | Avoid |
|---|---|---|
| Guard (early exit) | `if` with braces and early `return` | `return condition ? value : null;` |
| Choosing one of two values | `condition ? a : b` | `if` / `else` assigning a variable declared without a value |
| Body | `if` with braces, body on its own lines | `if (x) { y; }`, `if (x) y;` |

#### Examples

Guard (early exit): a `return` where one of the values is `null` or an error result is written as a guard, not as `return condition ? a : b;`. A `condition ? a : null` that assigns a value or passes an argument is a choice of one of two values.

```js
if (response.error != null) {
    console.error(`Error with status ${response.error.status}.`, response.error);
    return null;
}

return response.data;
```

Choosing one of two values:

```js
let previewMaximum = thread.pin === true ? boardConfiguration.threadPinReplyPreviewMaximum : boardConfiguration.threadReplyPreviewMaximum;
```

Body:

```js
if (minutes < 10) {
    minutes = `0${minutes}`;
}
```
