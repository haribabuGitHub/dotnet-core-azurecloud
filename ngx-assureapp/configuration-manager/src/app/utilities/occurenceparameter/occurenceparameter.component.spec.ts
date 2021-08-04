import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OccurenceparameterComponent } from './occurenceparameter.component';

describe('OccurenceparameterComponent', () => {
  let component: OccurenceparameterComponent;
  let fixture: ComponentFixture<OccurenceparameterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OccurenceparameterComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OccurenceparameterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
