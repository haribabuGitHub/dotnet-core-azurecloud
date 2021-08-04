import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FacilityInfoSectionComponent } from './facility-info-section.component';

describe('FacilityInfoSectionComponent', () => {
  let component: FacilityInfoSectionComponent;
  let fixture: ComponentFixture<FacilityInfoSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ FacilityInfoSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FacilityInfoSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
