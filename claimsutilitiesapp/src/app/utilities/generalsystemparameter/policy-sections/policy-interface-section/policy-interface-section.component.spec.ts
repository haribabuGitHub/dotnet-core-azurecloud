import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PolicyInterfaceSectionComponent } from './policy-interface-section.component';

describe('PolicyInterfaceSectionComponent', () => {
  let component: PolicyInterfaceSectionComponent;
  let fixture: ComponentFixture<PolicyInterfaceSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PolicyInterfaceSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PolicyInterfaceSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
