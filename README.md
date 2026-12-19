# CampusCab

[Open the booking demo](https://ramakrishnakadimi.github.io/CampusCab/)

A passenger booking simulator for trips between LPU and five destinations in Punjab. The C# app runs in the browser with Blazor WebAssembly. Leaflet renders an interactive road map. Anyone can try a trip without signing in.

![CampusCab booking screen](CampusCab.png)

## Try a booking

1. Select LPU campus and Jalandhar City Station. Compare the estimated fare and duration. Swap the endpoints to see the reverse route.
2. Set the passenger count to five. Only XL has enough seats.
3. Pick a future time in India within 30 days, then book. Open My trips and refresh to see the saved reservation.
4. Try another trip at the same time. Cancel the original reservation and use Book again to free and reuse that slot.

## How it works

The route table stores 30 directional journeys between six approximate stops. The fare is the vehicle base price plus the per-kilometre rate times distance, rounded to the nearest rupee. Mini, Sedan and XL seat up to 3, 4 and 6 passengers. Fare rates are illustrative. This independent portfolio project has no university affiliation.

This is a local simulation. Bookings stay in browser storage on the current device and can be cleared by removing site data. There is no driver dispatch, account service, payment processing, GPS or live traffic. Map coverage is limited to the demo area.

## Development

Install a .NET 8 SDK and run `dotnet run --project src`. Open the local URL printed in Terminal. The Razor view in `src/App.razor` handles the layout. Its C# code in `App.razor.cs` coordinates the following components.

| C# file | Responsibility |
| --- | --- |
| BookingService.cs | Validate capacity and pickup times, prevent overlapping trips and manage history |
| FareCalculator.cs | Calculate and round rupee quotes |
| RouteService.cs | Load and validate all 30 routes |
| Trip.cs | Track cancellation, time conflicts and trip status |
| Vehicle.cs | Define seat limits and fares |

Leaflet and `src/wwwroot/map.js` render the map. The JavaScript file also provides browser storage access.

Run `dotnet run --project tests` for 12 automated checks using the bundled route data. No network calls are made by the tests.

The docs directory contains the prebuilt site. To update it from the repository root, run the commands below and commit the new build. GitHub Pages serves main, /docs.

```sh
dotnet publish src -c Release -o ./bin/site
cp -R ./bin/site/wwwroot/. docs/
touch docs/.nojekyll
```

## Map credits

Roads and route data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the [Open Database License](https://opendatacommons.org/licenses/odbl/1-0/). The derived route and road databases are included under the same license in src/wwwroot/routes.json and roads.json. Roads are a regional extract from Overpass. Driving paths, distance and duration estimates come from [OSRM](https://project-osrm.org/). The included Leaflet distribution has its own license in src/wwwroot/Leaflet-LICENSE.txt.
