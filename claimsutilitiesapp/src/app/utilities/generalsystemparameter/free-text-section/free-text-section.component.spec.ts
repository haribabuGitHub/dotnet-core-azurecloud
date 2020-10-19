import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { FreeTextSectionComponent } from './free-text-section.component';

describe('FreeTextSectionComponent', () => {
  let component: FreeTextSectionComponent;
  let fixture: ComponentFixture<FreeTextSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ FreeTextSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(FreeTextSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
