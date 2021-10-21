import { Contact } from "./contact.model";
import { MappingStep } from "./step.model";

export interface Template {
    name: string;
    externalId: string;
    contacts: Contact[];
    steps: MappingStep[];
    location: string[];
}
