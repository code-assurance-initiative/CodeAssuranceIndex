# Subject tags

What kind of software a measured codebase is: how it is built up, what it is built with and which industry it serves. A delivery may
carry them in `subject.tags` ([cai-delivery-package.md](cai-delivery-package.md) §3.1, MINOR 1.4,
[decision 0027](../decisions/0027-a-delivery-says-what-kind-of-software-it-measured.md)).

**A tag describes; it never scores.** No tag enters the CAI, a lens, a band or a dimension, and no value is better than another.

## 1. Shape

```json
"tags": {
  "architecture": [{ "value": "vertical-slices", "precision": 0.80, "judged": 40 }],
  "frameworks":   [{ "value": "aspnetcore", "precision": 1.00, "judged": 12 }],
  "platforms":    [{ "value": "android", "precision": 1.00, "judged": 12 }],
  "industry":      { "value": "healthcare-life-sciences", "precision": 0.92, "judged": 12 }
}
```

| Field | Notes |
|---|---|
| `architecture`, `frameworks`, `platforms` | Every value the producer states for the codebase, in alphabetical order. Absent, never empty. |
| `industry` | At most one. Absent when the producer states none. |
| `value` | A value from §3. |
| `precision` | 0 to 1: of the codebases the producer gave this value in its check (§2), the share where the judges agreed with it. |
| `judged` | How many codebases that share is taken over. |

**A value that is not listed says nothing.** It does not say the codebase lacks the property: the producer may not have looked, may not
have been sure, or may not be good enough at that value to state it. So a share of all codebases ("x % are hexagonal") cannot be read
from the tags. A comparison between codebases that carry a value can.

## 2. When a producer may state a value

A wrong tag is worse than none. A producer states a value only when it has checked how often it is right about it:

1. on codebases it did not use to build or tune its tagging, drawn at random from all those it gave the value. A collection put
   together to contain the value makes the producer look more often right than it is;
2. against at least three judges who read the code, work apart and do not see the producer's answer. A judge may be a person or a
   language model. The right answer is what most of them say;
3. with at least 10 codebases it gave the value, and a precision of at least 0.75.

Where the producer is better at a value in some languages than in others, the check, the precision and the number are the language's own.
The numbers are the producer's, not the standard's, and a page that shows a tag says who stated it. A codebase's owner disputes a tag
where it disputes any other reading: with the producer ([CHALLENGE.md](../CHALLENGE.md) §3).

## 3. Values

The values of [decision 0040](../decisions/0040-more-kinds-of-software.md) are in the package from MINOR 1.6, Flutter
([decision 0028](../decisions/0028-flutter-is-a-framework-value.md)) from MINOR 1.5, every other from MINOR 1.4.

A value names a property of the code, not how to find it. A new value is added here by pull request with its definition.

**Architecture**: how the production code as a whole is organised. A codebase may have several.

| Value | The production code … |
|---|---|
| `vertical-slices` | is grouped by feature or business area, and the groups do not depend on each other, only on what they share. A modular monolith is one. |
| `clean-hexagonal-onion` | has a core that depends on no infrastructure; infrastructure and user interface depend on the core. |
| `ddd-tactical` | models its domain with aggregates, entities, value objects and domain events. |
| `cqrs` | separates the models or handlers that change state from those that read it. |
| `layered` | is divided by technical role into layers (receiving requests or showing the user interface, business logic, data access), each in folders, packages or projects of its own, and the calls go from the outer layer down to data access. |
| `event-driven` | has parts that work together by publishing events or messages that other parts subscribe to, over a message broker, a bus or an event dispatcher of its own. Handlers of user-interface events, and callbacks, do not count. |

**Frameworks**: what the production code is built on, as its build files and code show. A codebase that only mentions a framework, or
holds it in an example or a test, is not built on it. `angular` (Angular), `aspnetcore` (ASP.NET Core), `axum` (Axum), `chi` (chi),
`django` (Django), `express` (Express), `fastapi` (FastAPI), `flask` (Flask), `flutter` (Flutter), `gin` (Gin), `gorilla-mux` (Gorilla
mux), `grpc` (gRPC), `hono` (Hono), `jetpack-compose` (Jetpack Compose), `laravel` (Laravel), `nestjs` (NestJS), `nextjs` (Next.js),
`rails` (Ruby on Rails), `react` (React), `react-native` (React Native), `spring-boot` (Spring Boot), `streamlit` (Streamlit), `tauri`
(Tauri), `vue` (Vue).

**Platforms**: where the application that the production code makes runs. A codebase may have several. A library, or a tool for developers
that is not itself such an application, runs neither on the web, on a server nor on the desktop.

| Value | The application … |
|---|---|
| `android` | is an Android application, or a library made for them. |
| `desktop` | has a window of its own on Windows, macOS or Linux. A program that runs in a terminal is not one. |
| `ios` | is an iOS application, or a library made for them. |
| `server` | keeps running and answers requests from other programs or browsers over a network. |
| `web` | has a user interface that runs in a browser. |

**Industry**: whom the software serves.

| Value | Serves |
|---|---|
| `agriculture-food` | farming, food production |
| `developer-tools-infrastructure` | people who build or run software: libraries, frameworks, developer tools, databases |
| `education` | schools, universities and training, in real use |
| `energy-utilities` | power, water, heating |
| `finance-banking` | banks, payments, investment, accounting |
| `general-business-software` | any business: customer records, planning, documents |
| `healthcare-life-sciences` | hospitals, patients, medicine, biology |
| `insurance` | insurers |
| `learning-and-examples` | a reader: a course, a tutorial, a demo, a sample or a starter template, not meant for real use |
| `manufacturing-industrial` | factories, machines, industrial control |
| `media-entertainment-games` | news, music, video, games |
| `professional-services` | law, consulting, recruiting |
| `public-sector` | government and public administration |
| `real-estate-construction` | property, building |
| `research-science` | research outside medicine and biology |
| `retail-ecommerce` | shops, online and not |
| `security` | people who protect or test systems |
| `telecommunications` | network operators |
| `transport-logistics` | transport, freight, vehicles, maps |
| `travel-hospitality` | travel, hotels, restaurants |
