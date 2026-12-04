# Xtramile Weather

A small weather application: users browse a catalog of countries and cities, view the current
conditions for a city, and attach notes to it.

## Language

**Country**:
A nation in the catalog, identified by its ISO 3166-1 alpha-2 **CountryCode**.
_Avoid_: Nation, region

**CountryCode**:
The two-letter ISO 3166-1 alpha-2 code that identifies a **Country** (for example, `ID`).
_Avoid_: Country id, country key

**City**:
A city in the catalog that belongs to exactly one **Country**. A **City** is the target of a
weather lookup and of a **WeatherNote**.
_Avoid_: Location, place, town

**WeatherSnapshot**:
The current weather for one **City** at one instant, with temperatures held in Celsius. It is
read-only and never persisted.
_Avoid_: Weather, forecast, reading

**Temperature**:
A temperature value stored in Celsius. Fahrenheit is only an input format used by the weather
provider.
_Avoid_: Temp, degrees

**DewPoint**:
The **Temperature** at which air becomes saturated, derived from a **Temperature** and a
**RelativeHumidity**.
_Avoid_: Dew, dew temperature

**RelativeHumidity**:
The amount of water vapour in the air as a percentage from 0 to 100.
_Avoid_: Humidity (when the unit matters)

**Wind**:
The wind at a **City**, held as speed in km/h plus an optional direction in degrees and a
16-point compass label.
_Avoid_: Breeze, airflow

**SkyCondition**:
The provider's short condition (`Clear`, `Clouds`, `Rain`) plus a human-readable description
and an icon code.
_Avoid_: Weather type, forecast

**WeatherNote**:
A free-text note created by a user for a **City**. Multiple notes may exist for the same
**City**; each records when it was created.
_Avoid_: Log, comment, journal
