import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { InterfaceCodeMappingComponent } from './interface-code-mapping.component';

describe('InterfaceCodeMappingComponent', () => {
  let component: InterfaceCodeMappingComponent;
  let fixture: ComponentFixture<InterfaceCodeMappingComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ InterfaceCodeMappingComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(InterfaceCodeMappingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
