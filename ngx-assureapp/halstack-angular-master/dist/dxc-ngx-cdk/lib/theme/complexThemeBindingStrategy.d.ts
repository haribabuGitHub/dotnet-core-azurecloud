import { MappingStrategy } from "./mappingStrategy";
export declare class ComplexThemeBindingStrategy implements MappingStrategy {
    constructor();
    setLightness(hexColor: String, newLightness: number): any;
    setOpacity(hexColor: String, newOpacity: number): string;
    bindProperties(theme: any, tokens: any): any;
}
