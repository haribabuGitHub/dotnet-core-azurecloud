import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DeductiblesMappingSectionComponent } from './deductibles-mapping-section.component';

describe('DeductiblesMappingSectionComponent', () => {
  let component: DeductiblesMappingSectionComponent;
  let fixture: ComponentFixture<DeductiblesMappingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DeductiblesMappingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DeductiblesMappingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
