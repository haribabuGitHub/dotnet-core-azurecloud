import { MappingStrategy } from "./mappingStrategy";
export declare class BindingContext {
    private mappingStrategy;
    constructor(mappingStrategy: MappingStrategy);
    setMappingStrategy(mappingStrategy: MappingStrategy): void;
    bindProperties(theme: any): any;
}
