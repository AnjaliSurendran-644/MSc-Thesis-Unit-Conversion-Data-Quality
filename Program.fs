// Define units
[<Measure>] type km
[<Measure>] type mi
[<Measure>] type h

// Conversion constants
let kmh_to_mph = 0.621371192237334
let mph_to_kmh = 1.0 / kmh_to_mph

// Initial value
let originalSpeed = 123.456<km/h>
let mutable speed = originalSpeed

let iterations = 50

printfn "Original value: %A" originalSpeed

for i in 1 .. iterations do
    // Convert km/h → mph
    let mph = (float speed) * kmh_to_mph
    // Convert back mph → km/h
    let kmh = mph * mph_to_kmh
    speed <- kmh * 1.0<km/h>

printfn "Final value after %d conversions: %A" iterations speed

let difference = abs ((float originalSpeed) - (float speed))
let percentageError = (difference / (float originalSpeed)) * 100.0

printfn "Difference: %f" difference
printfn "Percentage Error: %.10f%%" percentageError
