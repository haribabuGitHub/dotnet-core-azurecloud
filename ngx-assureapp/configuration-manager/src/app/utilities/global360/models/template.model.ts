import { Address } from "./address.model";
import { Contact } from "./contact.model";
import { MappingStep } from "./step.model";

export interface Template {
    name: string;
    externalId: string;
    contacts: Contact[];
    // addresses: Address[];
    steps: MappingStep[];
    location: string[];
}
