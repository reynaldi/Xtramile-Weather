# Compute dew point instead of using One Call

OpenWeatherMap's Current Weather 2.5 endpoint does not return `dew_point`, while One Call 3.0/4.0
does but requires a separate subscription and a latitude/longitude lookup. We call 2.5 with
imperial units and derive dew point in Domain from the Celsius temperature and relative humidity
using the Magnus formula. This keeps the integration to one call per request and makes the rule
testable offline. If the product later needs provider-supplied dew point, switching to One Call
is a local change to the `IWeatherService` adapter.

**Consequences**: Dew point is `null` when relative humidity is 0%, because the formula is
undefined there.
