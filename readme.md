# Manatee Sightings (C# Console)

A console application that analyzes manatee sighting data by location and date.

## Features

- Stores sighting data using arrays and 2D arrays
- Computes:
  - Peak sighting date and number (per location)
  - Average sightings (per location)
  - Highest-average location overall
- Converts month numbers from dates into month names (Jan–Dec)

## Key Classes

- `ManateeSighting`  
  Holds data for one location and computes peak, month labels, and average.
- `SightingManager`  
  Builds an array of `ManateeSighting` objects and finds the top location.

## Example Output

The program prints each location’s data, average, peak date/number, and the highest-average location.

## How to run

1. Open the project in Visual Studio (or run from the command line).
2. Run the program.
3. View results in the console.

## Status

Completed (school practice project).

## Reflection

This project is simple and uses a data object together with a manager object.  
Through this project, I learned the value of having a `Compute()` method that calculates all derived data after the raw data is set, instead of spreading logic across multiple places.

This design helped me treat the class not just as a data container, but as a unit that manages its own internal state, making the overall process cleaner and easier to understand.

## Screenshot

![Manatee Sighting](screenshots/manatee.png)
