// Assets\Scripts\City\CityGenerator.cs
using System;
using UnityEngine;

public static class CityConstants
{
    // City Generation
    public const int MinDistanceCorner = 4;
    public const int MinDistanceBorder = 6;
    public const int MinDistanceStreet = 3;
    public const int DefaultMinSize = 16;
    public const int DefaultMaxSize = 28;
    public const int MaxGenerationRetries = 5;

    // Camera Settings
    public const float CameraZoomSpeed = 15f;
    public const float CameraMinZoom = 15.0f;
    public const float CameraMaxZoom = 75.0f;
    public const float CameraDefaultZoom = 20.0f;
    public const float CameraParallaxSpeedMidground = 1.20f;
    public const float CameraManualMoveSpeed = 75f;

    // World Space Conversion
    public const float CellToWorldMultiplier = 1f;
}

public enum Direction
{
    None,
    North,
    South,
    East,
    West
}

public class CityGenerator : MonoBehaviour
{
    public Location _currentLocation;

    private Vector2Int citySize = new Vector2Int(10, 10);
    private int minSize = CityConstants.DefaultMinSize;
    private int maxSize = CityConstants.DefaultMaxSize;
    private int minDistanceCorner = CityConstants.MinDistanceCorner;
    private int minDistanceBorder = CityConstants.MinDistanceBorder;
    private int minDistanceStreet = CityConstants.MinDistanceStreet;


    private CityMap myCity;

    public Location CurrentLocation
    {
        get { return _currentLocation; }
        set
        {
            _currentLocation = value;
            if (_currentLocation == null)
            {
                Debug.LogWarning("CityGenerator: CurrentLocation set to null, skipping generation.");
                return;
            }
            GenerateAndDrawCity();
        }
    }

    private void Start()
    {
        if (CurrentLocation == null)
        {
            Debug.LogError("CityGenerator: no CurrentLocation assigned.");
            return;
        }
        GenerateAndDrawCity();
    }


    public CityGenerationTestResult RunGenerationTest(Location location)
    {
        var result = new CityGenerationTestResult
        {
            locationName = location != null ? location.name : "<NULL>",
            success = false,
            validationPassed = false,
            attempts = 0
        };

        if (location == null)
        {
            result.exception = "Location reference is null.";
            return result;
        }

        // Preserve the scene generator's currently selected location.
        Location previousLocation = _currentLocation;
        CityMap previousCity = myCity;

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            _currentLocation = location;
            myCity = null;

            // Each country starts with its original location-based seed.
            SeededRandom.SetSeed(location);
            result.initialSeed = SeededRandom.CurrentSeed;

            // Use the scene's biome provider if available.
            CityBuilder cityBuilder = GetComponent<CityBuilder>();

            BiomeTileProvider provider = cityBuilder != null
                ? cityBuilder.biomeTileProvider
                : null;

            bool generated = false;
            string lastException = null;

            for (int attempt = 1;
                 attempt <= CityConstants.MaxGenerationRetries;
                 attempt++)
            {
                result.attempts = attempt;

                var attemptTimer = System.Diagnostics.Stopwatch.StartNew();

                try
                {
                    myCity = GenerateCityForLocation(provider);

                    if (myCity == null)
                        throw new InvalidOperationException("Generation returned null.");

                    ValidateGeneratedCity(myCity, out string validationMessage);

                    if (!string.IsNullOrEmpty(validationMessage))
                        throw new InvalidOperationException(validationMessage);

                    attemptTimer.Stop();

                    Debug.Log(
                        $"[City Test] {location.name} " +
                        $"attempt {attempt}: {attemptTimer.ElapsedMilliseconds} ms"
                    );

                    generated = true;
                    break;
                }
                catch (Exception ex)
                {
                    attemptTimer.Stop();

                    lastException = ex.ToString();
                    myCity = null;

                    Debug.LogError(
                        $"[City Test] {location.name} " +
                        $"attempt {attempt} FAILED " +
                        $"after {attemptTimer.ElapsedMilliseconds} ms\n{ex}"
                    );

                    if (attempt < CityConstants.MaxGenerationRetries)
                        SeededRandom.IncrementSeed();
                }
            }

            result.finalSeed = SeededRandom.CurrentSeed;
            result.success = generated;
            result.validationPassed = generated;

            if (!generated)
            {
                result.exception = lastException ??
                    "Generation failed without an exception.";
            }
            else
            {
                result.validationMessage = "Basic CityMap validation passed.";
            }
        }
        catch (Exception ex)
        {
            result.exception = ex.ToString();
            result.finalSeed = SeededRandom.CurrentSeed;
        }
        finally
        {
            stopwatch.Stop();

            result.generationTimeMs = stopwatch.ElapsedMilliseconds;

            // Don't retain the generated city after this test.
            myCity = previousCity;

            // Restore the original scene location.
            _currentLocation = previousLocation;
        }

        return result;
    }

    private void ValidateGeneratedCity(
        CityMap city,
        out string validationMessage)
    {
        validationMessage = null;

        if (city == null)
        {
            validationMessage = "CityMap is null.";
            return;
        }

        if (city.Rows <= 0)
        {
            validationMessage = $"Invalid row count: {city.Rows}";
            return;
        }

        if (city.Columns <= 0)
        {
            validationMessage = $"Invalid column count: {city.Columns}";
            return;
        }
    }


    public void Regenerate()
    {
        if (CurrentLocation == null) return;
        GenerateAndDrawCity();
    }

    private void GenerateAndDrawCity()
    {
        CityBuilder cityBuilder = gameObject.GetComponent<CityBuilder>();
        if (cityBuilder == null)
        {
            Debug.LogError("CityGenerator: CityBuilder component not found on this GameObject");
            return;
        }

        GenerateCity(cityBuilder.biomeTileProvider);
        if (myCity == null)
            return;

        // [city-size] pre-build snapshot: things knowable before placement.
        if (myCity.Stats != null)
        {
            int connections = _currentLocation.GetConnectionCount();
            bool hasAirport = _currentLocation.hasAirport;
            bool hasOcean = _currentLocation.BorderingSeas != null &&
                            _currentLocation.BorderingSeas.Length > 0;

            Debug.Log(
                $"[city-size] phase=pre-build loc={_currentLocation.name} " +
                $"seed={SeededRandom.CurrentSeed} " +
                $"rows={myCity.Rows} cols={myCity.Columns} cells={myCity.Stats.TotalGridCells} " +
                $"connections={connections} hasAirport={hasAirport} hasOcean={hasOcean} " +
                $"exits=n/a " +
                $"theme={_currentLocation.theme} densityTarget={GetThemeDensityTarget(_currentLocation.theme):F2}");
        }

        cityBuilder.DrawCity(myCity);
    }

    private static float GetThemeDensityTarget(Theme theme)
    {
        switch (theme)
        {
            case Theme.Farming: return 0.2f;
            case Theme.Residential: return 0.5f;
            case Theme.Banking: return 0.8f;
            case Theme.Bureaucratic: return 0.7f;
            case Theme.Luxury: return 0.6f;
            case Theme.Industrial: return 0.4f;
            case Theme.Commercial: return 0.7f;       // generic shops, everyday economy
            case Theme.Shady: return 0.35f;            // black markets, gambling, illegal trade
            case Theme.Recycling: return 0.25f;        // trash conversion, salvage economy
            case Theme.Travel: return 0.35f;          // logistics, inventory expansion, travel services
            case Theme.Fashion: return 0.65f;         // clothing, styling, appearance systems
            case Theme.Health: return 0.7f;          // healing, condition reset, body modifications
            case Theme.Cooking: return 0.6f;         // restaurants, cooking tools, culinary density
            case Theme.Learning: return 0.6f;        // schools, books, knowledge systems
            case Theme.Cultural: return 0.5f;        // museums, exhibitions, “credits”, history
            case Theme.Animals: return 0.25f;         // zoos, animal interactions, creature systems
            case Theme.Music: return 0.5f;           // concerts, instruments, environmental audio effects
            case Theme.Sport: return 0.3f;           // gyms, physical stat modifiers, stadium events
            case Theme.WeatherControl: return 0.4f;  // forecasting influence, climate services, gear shops
            case Theme.Holiday: return 0.45f;         // temporary festivals, tourism spikes
            case Theme.Spooky: return 0.35f;          // anomalies, perception distortion, strange events
            default: return 0.5f;
        }
    }

    private void GenerateCity(BiomeTileProvider biomeTileProvider)
    {
        myCity = null;

        if (_currentLocation == null)
        {
            Debug.LogError("No Location found to generate a city");
            return;
        }

        SeededRandom.SetSeed(_currentLocation);
        bool success = false;
        int maxRetries = CityConstants.MaxGenerationRetries;
        int attempt = 0;

        while (!success && attempt < maxRetries)
        {
            try
            {
                attempt++;

                myCity = GenerateCityForLocation(biomeTileProvider);

                success = true;
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"City generation failed!\n" +
                    $"Location: {_currentLocation.name}\n" +
                    $"Attempt: {attempt}\n" +
                    $"Seed: {SeededRandom.CurrentSeed}\n" +
                    $"Exception: {ex}"
                );

                if (attempt < maxRetries)
                    SeededRandom.IncrementSeed();
            }
        }
        if (myCity == null) return;

        var stats = new CityGenerationStats
        {
            Rows = myCity.Rows,
            Cols = myCity.Columns,
            Attempts = attempt,
            Seed = SeededRandom.CurrentSeed,
            LocationId = _currentLocation.name,
        };
        myCity.Stats = stats;
    }

    private CityMap GenerateCityForLocation(BiomeTileProvider biomeTileProvider)
    {
        citySize.x = DetermineCitySize();
        citySize.y = DetermineCitySize();
        BeachRule beachRule = biomeTileProvider != null
            ? biomeTileProvider.GetBeachRule(_currentLocation)
            : BeachRule.OneRow;
        return new CityMap(citySize, _currentLocation, beachRule);
    }

    private int DetermineCitySize()
    {
        int dynamicMinSize = ((_currentLocation.GetConnectionCount() / 2) * minDistanceBorder) + (2 * minDistanceCorner);
        int dynamicMaxSize = (_currentLocation.GetConnectionCount() * minDistanceBorder) + (2 * minDistanceCorner);
        int localMinSize = Mathf.Max(minSize, dynamicMinSize);
        int localMaxSize = 2 * localMinSize;

        int halfSize = SeededRandom.GetRandomIntInRange(localMinSize / 2, localMaxSize / 2);
        int evenSize = (halfSize * 2);

        return evenSize;
    }
}


[Serializable]
public class CityGenerationTestResult
{
    public string locationName;
    public bool success;
    public bool validationPassed;

    public int attempts;
    public int initialSeed;
    public int finalSeed;

    public long generationTimeMs;

    public string validationMessage;
    public string exception;

    public string Status =>
        success && validationPassed ? "SUCCESS" : "FAILED";
}
