import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OneincSectionComponent } from './oneinc-section.component';

describe('OneincSectionComponent', () => {
  let component: OneincSectionComponent;
  let fixture: ComponentFixture<OneincSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OneincSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OneincSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
