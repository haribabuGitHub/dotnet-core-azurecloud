import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SupplementalfielddataSectionComponent } from './supplementalfielddata-section.component';

describe('SupplementalfielddataSectionComponent', () => {
  let component: SupplementalfielddataSectionComponent;
  let fixture: ComponentFixture<SupplementalfielddataSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [SupplementalfielddataSectionComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SupplementalfielddataSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
