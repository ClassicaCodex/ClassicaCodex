// Makes Resources/mipmap-xxxhdpi/icon_art.png from the iPad's icon:
//   swift Tools/icon.swift ../ClassicaCodex.iOS/Assets.xcassets/AppIcon.appiconset/AppIcon-1024.png Resources/mipmap-xxxhdpi/icon_art.png
//
// Android cuts its own shape from the middle two thirds of an icon, so the
// picture is drawn small enough for the book's corners to survive a circle.
// The room around it is filled with lapis from the picture's own top left
// corner, where there is nothing else, and the picture's edges fade into it.
import CoreGraphics
import Foundation
import ImageIO
import UniformTypeIdentifiers

let paths = CommandLine.arguments
let source = CGImageSourceCreateWithURL(URL(fileURLWithPath: paths[1]) as CFURL, nil)!
let art = CGImageSourceCreateImageAtIndex(source, 0, nil)!

let side = 432.0
let drawn = side * 0.60
let edge = (side - drawn) / 2
let scale = drawn / Double(art.width)

func canvas(_ space: CGColorSpace, _ info: UInt32) -> CGContext {
    let made = CGContext(data: nil, width: Int(side), height: Int(side), bitsPerComponent: 8, bytesPerRow: 0, space: space, bitmapInfo: info)!
    made.interpolationQuality = .high
    return made
}

let icon = canvas(CGColorSpace(name: CGColorSpace.sRGB)!, CGImageAlphaInfo.noneSkipLast.rawValue)

// The plain corner, mirrored at every join so that no join shows.
let plain = art.cropping(to: CGRect(x: 0, y: 0, width: 250, height: 600))!
let (w, h) = (250 * scale, 600 * scale)
for column in 0...Int(side / w) {
    for row in 0...Int(side / h) {
        icon.saveGState()
        icon.translateBy(x: (Double(column) + (column % 2 == 1 ? 1 : 0)) * w, y: (Double(row) + (row % 2 == 1 ? 1 : 0)) * h)
        icon.scaleBy(x: column % 2 == 1 ? -1 : 1, y: row % 2 == 1 ? -1 : 1)
        icon.draw(plain, in: CGRect(x: -0.4, y: -0.4, width: w + 0.8, height: h + 0.8))
        icon.restoreGState()
    }
}

// White where the picture shows, fading to black at its edges.
let fade = 8.0
let mask = canvas(CGColorSpaceCreateDeviceGray(), CGImageAlphaInfo.none.rawValue)
for step in 0...Int(fade) {
    let inset = edge + Double(step)
    mask.setFillColor(gray: Double(step) / fade, alpha: 1)
    mask.fill(CGRect(x: inset, y: inset, width: side - 2 * inset, height: side - 2 * inset))
}

icon.clip(to: CGRect(x: 0, y: 0, width: side, height: side), mask: mask.makeImage()!)
icon.draw(art, in: CGRect(x: edge, y: edge, width: drawn, height: drawn))

let written = CGImageDestinationCreateWithURL(URL(fileURLWithPath: paths[2]) as CFURL, UTType.png.identifier as CFString, 1, nil)!
CGImageDestinationAddImage(written, icon.makeImage()!, nil)
CGImageDestinationFinalize(written)
