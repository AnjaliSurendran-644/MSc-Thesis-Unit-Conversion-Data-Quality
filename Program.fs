[<Measure>] type km
[<Measure>] type m
[<Measure>] type mi
[<Measure>] type ft
[<Measure>] type h
[<Measure>] type s

[<EntryPoint>]
let main argv =

    let kmh_to_mps = 1000.0 / 3600.0
    let mps_to_mph = 2.23693629
    let mph_to_fts = 1.46666667
    let fts_to_kmh = 1.09728

    let originalSpeed = 123.456<km/h>
    let mutable speed = originalSpeed

    let iterations = 1000

    for i in 1 .. iterations do
        let mps = (float speed) * kmh_to_mps
        let mph = mps * mps_to_mph
        let fts = mph * mph_to_fts
        let kmh = fts * fts_to_kmh
        speed <- kmh * 1.0<km/h>

    let difference = abs ((float originalSpeed) - (float speed))
    let percentageError = (difference / (float originalSpeed)) * 100.0

    printfn "Original: %f" (float originalSpeed)
    printfn "Final: %f" (float speed)
    printfn "Difference: %e" difference
    printfn "Percentage Error: %e%%" percentageError

    0